[Home](../Home.md) / [Site Templates](../Site-Templates.md) / Contact Form <!-- wikidown:breadcrumb -->

# Contact Form

Add a contact form to a published page with an example component,
`<contact-form>`, and [Formspree](https://formspree.io), a service that
emails you what visitors submit. Your site stays static: there is no
server to run.

The form is ordinary HTML in the page. The component sends it in the
background and shows a thank-you or error message, so visitors stay on
your site. If JavaScript is off, the form still sends, and Formspree shows
its own thank-you page.

`<contact-form>` is an example to copy, not part of the starter theme.
The copy is yours to change.

## Set it up

1. **Create a form in Formspree** and copy its address, which looks like
   `https://formspree.io/f/abcdwxyz`.

2. **Turn off reCAPTCHA** in the form's settings, under Spam protection.
   Formspree's reCAPTCHA step sends visitors to a page on formspree.io,
   which can't happen in a background request.

3. **Copy the two files** into your wiki's `assets/components/` folder:
   [contact-form.js](../assets/components/contact-form.js) and
   [contact-form.css](../assets/components/contact-form.css). In
   PowerShell, from the repo root:

   ```powershell
   New-Item -ItemType Directory -Force docs/assets/components
   Invoke-WebRequest https://wikidown.org/assets/components/contact-form.js -OutFile docs/assets/components/contact-form.js
   Invoke-WebRequest https://wikidown.org/assets/components/contact-form.css -OutFile docs/assets/components/contact-form.css
   ```

4. **Load them in `_config.yml`.** If you already have a `web_components`
   section, add these lines to its lists:

   ```yaml
   wikidown:
     web_components:
       modules:
         - /assets/components/contact-form.js
       styles:
         - /assets/components/contact-form.css
       tags:
         - contact-form
   ```

5. **Put the form in a page**, with your own form address in `action`:

   ```html
   <contact-form success="Thanks! We'll reply within two days.">
     <form action="https://formspree.io/f/YOUR_FORM_ID" method="POST">
       <label for="cf-name">Name</label>
       <input id="cf-name" name="name" autocomplete="name" required>

       <label for="cf-email">Email</label>
       <input id="cf-email" name="email" type="email" autocomplete="email" required>

       <label for="cf-message">Message</label>
       <textarea id="cf-message" name="message" rows="5" required></textarea>

       <input type="text" name="_gotcha" style="display:none" tabindex="-1" autocomplete="off">
       <button type="submit">Send message</button>
     </form>
   </contact-form>
   ```

6. **Publish, then send yourself a test message** from the live page.

## Changing the form

| Markup | Meaning |
|---|---|
| `success` attribute | The message shown after sending. Default: "Thanks! Your message has been sent." |
| `action` on the form | Where the form is sent |
| `name` on a field | The field's label in the email you receive. Fields without a `name` aren't sent |
| `required`, `type="email"` | The browser checks these before sending |
| `_gotcha` field | Hidden from people. Formspree silently drops submissions that fill it in, which catches simple spam bots |

Add, remove or rename fields in the page. The script sends whatever is in
the form. If sending fails, the message says why when Formspree gives a
reason, and the visitor keeps what they typed.

## Good to know

- **The form address is public.** Anyone can read it in the page source,
  as with any form on a static site. It lets people send to you, not read
  your submissions.
- **It works only on the published site.** The web editor's preview and
  the page as shown on github.com don't run components, and github.com
  strips forms.
- **Other services work too** if they accept a form POST from another site
  and answer with JSON. Change `action`.

To load other components, see [Web Components](Web-Components.md).
