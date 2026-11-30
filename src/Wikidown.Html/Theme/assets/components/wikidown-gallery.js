// Reference implementation of <wikidown-gallery>: a photo grid whose
// thumbnails open a lightbox. Load with:
//   wikidown:
//     web_components:
//       modules: [/assets/components/wikidown-gallery.js]
//       styles: [/assets/components/wikidown-gallery.css]
//       tags: [wikidown-gallery]
//
// The contract: each child <figure> holds an <a href="full.jpg"> wrapping an
// <img> thumbnail, plus an optional <figcaption>. Attributes: label (the
// gallery's accessible name), layout ("grid"), columns (a hint). Without
// JavaScript the links still open the full images, so pages never depend
// on this file. Another implementation can replace it by registering the
// same tag from a different module.

class WikidownGallery extends HTMLElement {
  static observedAttributes = ["label", "columns"];

  #dialog = null;
  #index = 0;

  connectedCallback() {
    if (!this.hasAttribute("role")) this.setAttribute("role", "group");
    this.#sync();
    this.addEventListener("click", this.#onClick);
  }

  disconnectedCallback() {
    this.removeEventListener("click", this.#onClick);
    this.#dialog?.remove();
    this.#dialog = null;
  }

  attributeChangedCallback() {
    this.#sync();
  }

  #sync() {
    const label = this.getAttribute("label");
    if (label) this.setAttribute("aria-label", label);
    const columns = parseInt(this.getAttribute("columns") ?? "", 10);
    if (columns > 0) this.style.setProperty("--wikidown-gallery-columns", String(columns));
    else this.style.removeProperty("--wikidown-gallery-columns");
  }

  get #items() {
    return [...this.querySelectorAll(":scope > figure")]
      .map((figure) => {
        const link = figure.querySelector("a[href]");
        const thumb = figure.querySelector("img");
        if (!link) return null;
        return {
          link,
          href: link.href,
          alt: thumb?.alt ?? "",
          caption: figure.querySelector("figcaption")?.textContent.trim() || thumb?.alt || "",
          width: link.dataset.width,
          height: link.dataset.height,
        };
      })
      .filter(Boolean);
  }

  #onClick = (event) => {
    if (event.defaultPrevented || event.button !== 0) return;
    if (event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
    const link = event.target.closest("a[href]");
    if (!link || !this.contains(link)) return;
    const index = this.#items.findIndex((item) => item.link === link);
    if (index < 0) return;
    event.preventDefault();
    this.#show(index);
  };

  #show(index) {
    const items = this.#items;
    if (items.length === 0) return;
    this.#index = (index + items.length) % items.length;
    const item = items[this.#index];
    const dialog = this.#dialog ?? this.#createDialog();

    const img = dialog.querySelector("img");
    img.removeAttribute("width");
    img.removeAttribute("height");
    if (item.width && item.height) {
      img.width = Number(item.width);
      img.height = Number(item.height);
    }
    img.src = item.href;
    img.alt = item.alt;
    dialog.querySelector("figcaption").textContent = item.caption;
    dialog.querySelector(".wikidown-lightbox-count").textContent = `${this.#index + 1} / ${items.length}`;
    const single = items.length < 2;
    dialog.querySelector(".wikidown-lightbox-prev").hidden = single;
    dialog.querySelector(".wikidown-lightbox-next").hidden = single;

    if (!dialog.open) {
      dialog.showModal();
      dialog.querySelector(".wikidown-lightbox-close").focus();
    }
  }

  #createDialog() {
    const dialog = document.createElement("dialog");
    dialog.className = "wikidown-lightbox";
    dialog.setAttribute("aria-label", this.getAttribute("label") || "Image viewer");
    dialog.innerHTML = `
      <span class="wikidown-lightbox-count" aria-live="polite"></span>
      <button type="button" class="wikidown-lightbox-close" aria-label="Close">×</button>
      <button type="button" class="wikidown-lightbox-prev" aria-label="Previous image">‹</button>
      <figure><img alt=""><figcaption></figcaption></figure>
      <button type="button" class="wikidown-lightbox-next" aria-label="Next image">›</button>`;
    dialog.querySelector(".wikidown-lightbox-close").addEventListener("click", () => dialog.close());
    dialog.querySelector(".wikidown-lightbox-prev").addEventListener("click", () => this.#show(this.#index - 1));
    dialog.querySelector(".wikidown-lightbox-next").addEventListener("click", () => this.#show(this.#index + 1));
    dialog.addEventListener("keydown", (event) => {
      if (event.key === "ArrowLeft") { event.preventDefault(); this.#show(this.#index - 1); }
      else if (event.key === "ArrowRight") { event.preventDefault(); this.#show(this.#index + 1); }
    });
    // A click on the dark area around the image closes, like most lightboxes.
    dialog.addEventListener("click", (event) => {
      if (event.target === dialog) dialog.close();
    });
    dialog.addEventListener("close", () => {
      dialog.querySelector("img").removeAttribute("src");
      // After the browser's own focus restore, which goes to the thumbnail
      // that opened the dialog rather than the one last viewed.
      const link = this.#items[this.#index]?.link;
      requestAnimationFrame(() => link?.focus());
    });
    document.body.append(dialog);
    return (this.#dialog = dialog);
  }
}

if (!customElements.get("wikidown-gallery")) {
  customElements.define("wikidown-gallery", WikidownGallery);
}
