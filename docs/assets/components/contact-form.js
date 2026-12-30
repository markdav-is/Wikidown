// Example component: <contact-form>, which sends the form inside it in the
// background, so visitors stay on the page. Written for Formspree, but any
// service works if it accepts a cross-origin form POST and answers with JSON.
//
// Copy this file and contact-form.css into your wiki's assets/components/,
// then load them in _config.yml:
//   wikidown:
//     web_components:
//       modules: [/assets/components/contact-form.js]
//       styles: [/assets/components/contact-form.css]
//       tags: [contact-form]
//
// The contract: one child <form action="..." method="POST">. Attributes:
// success (the message shown after sending). Without JavaScript the form
// still posts, and the visitor sees the service's own thank-you page.

class ContactForm extends HTMLElement {
  #sending = false;

  connectedCallback() {
    this.addEventListener("submit", this.#onSubmit);
  }

  disconnectedCallback() {
    this.removeEventListener("submit", this.#onSubmit);
  }

  #onSubmit = async (event) => {
    const form = event.target;
    // getAttribute, because a field named "action" or "method" would hide
    // the form's own property.
    const action = form.getAttribute("action");
    if (event.defaultPrevented || !action || form.getAttribute("method")?.toLowerCase() !== "post") return;
    event.preventDefault();
    if (this.#sending) return;

    this.#sending = true;
    const status = this.#status(form);
    const body = new FormData(form, event.submitter);
    form.setAttribute("aria-busy", "true");
    status.dataset.state = "sending";
    status.textContent = "Sending…";

    try {
      const response = await fetch(action, {
        method: "POST",
        body,
        headers: { Accept: "application/json" },
      });
      if (response.ok) {
        // Not form.reset() or form.hidden: fields with those names hide them.
        HTMLFormElement.prototype.reset.call(form);
        form.setAttribute("hidden", "");
        status.dataset.state = "success";
        status.textContent = this.getAttribute("success") || "Thanks! Your message has been sent.";
        // The button that had focus is now hidden.
        status.focus();
      } else {
        this.#fail(status, await this.#reason(response));
      }
    } catch {
      this.#fail(status, "");
    } finally {
      this.#sending = false;
      form.removeAttribute("aria-busy");
    }
  };

  #fail(status, reason) {
    status.dataset.state = "error";
    status.textContent = `Your message wasn't sent. ${reason || "Please try again."}`;
  }

  // Formspree answers {"errors": [{"field": "email", "message": "should be an email"}]}.
  async #reason(response) {
    try {
      const { errors } = await response.json();
      return errors
        .filter((error) => error.message)
        .map((error) => (error.field ? `${error.field}: ${error.message}` : error.message))
        .join(", ");
    } catch {
      return "";
    }
  }

  #status(form) {
    let status = this.querySelector(":scope > .contact-form-status");
    if (!status) {
      status = document.createElement("p");
      status.className = "contact-form-status";
      status.setAttribute("role", "status");
      status.tabIndex = -1;
      form.after(status);
    }
    return status;
  }
}

if (!customElements.get("contact-form")) {
  customElements.define("contact-form", ContactForm);
}
