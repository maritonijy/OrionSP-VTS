const header = document.querySelector("#siteHeader");
const menuToggle = document.querySelector("#menuToggle");
const nav = document.querySelector("#siteNav");
const toast = document.querySelector("#toast");
const messengerUrl = "https://m.me/210048992181774";

const siteNavLinks = [...document.querySelectorAll(".site-nav a")];
const updateActiveNav = () => {
  const currentHash = window.location.hash || "#home";
  siteNavLinks.forEach((link) => {
    link.classList.toggle("active", link.getAttribute("href") === currentHash);
  });
};
window.addEventListener("hashchange", updateActiveNav);
updateActiveNav();

const yearElement = document.querySelector("#year");
if (yearElement) yearElement.textContent = "2026";

const sectionLabelUpdates = [
  [".services-section .section-heading .kicker", "Services"],
  [".product-section .section-heading .kicker", "Tires & products"],
  [".payment-copy .kicker", "Payment Methods"]
];
sectionLabelUpdates.forEach(([selector, label]) => {
  const element = document.querySelector(selector);
  if (element) element.innerHTML = `<i></i> ${label}`;
});

const callAheadNotice = document.querySelector(".hero-foot span:last-child");
if (callAheadNotice) {
  const aboutLink = document.createElement("a");
  aboutLink.className = "hero-callout";
  aboutLink.href = "#about";
  aboutLink.innerHTML = callAheadNotice.innerHTML;
  aboutLink.addEventListener("click", (event) => {
    event.preventDefault();
    document.querySelector("#about")?.scrollIntoView({ behavior: "smooth", block: "start" });
    const contactDetails = document.querySelector(".about-details");
    if (contactDetails) {
      contactDetails.classList.remove("contact-highlight");
      requestAnimationFrame(() => contactDetails.classList.add("contact-highlight"));
      window.setTimeout(() => contactDetails.classList.remove("contact-highlight"), 1900);
    }
  });
  callAheadNotice.replaceWith(aboutLink);
}


let lastScrollY = window.scrollY;

window.addEventListener("scroll", () => {
  const currentScrollY = window.scrollY;
  header.classList.toggle("scrolled", currentScrollY > 30);

  if (currentScrollY <= 80 || currentScrollY < lastScrollY - 4) {
    header.classList.remove("header-hidden");
  } else if (currentScrollY > lastScrollY + 4) {
    header.classList.add("header-hidden");
  }

  lastScrollY = currentScrollY;
});

window.addEventListener("mousemove", (event) => {
  if (event.clientY <= 90) {
    header.classList.remove("header-hidden");
  }
});

menuToggle.addEventListener("click", () => {
  nav.classList.toggle("open");
  menuToggle.textContent = nav.classList.contains("open") ? "×" : "☰";
});

document.querySelectorAll(".site-nav a, .brand, .nav-cta, .button, .card-link, .site-footer a").forEach((link) => {
  link.addEventListener("click", () => {
    nav.classList.remove("open");
    menuToggle.textContent = "☰";
  });
});

document.querySelectorAll('a[href="#community"], a[href="https://www.facebook.com/210048992181774/"], a[href="https://www.facebook.com/share/17qcM7W5uo/"]:not(.outline-button)').forEach((link) => {
  link.href = messengerUrl;
  link.target = "_blank";
  link.rel = "noreferrer";
});

const revealObserver = new IntersectionObserver((entries) => {
  entries.forEach((entry) => {
    if (entry.isIntersecting) {
      entry.target.classList.add("visible");
      revealObserver.unobserve(entry.target);
    }
  });
}, { threshold: 0.12 });

document.querySelectorAll(".reveal").forEach((element) => revealObserver.observe(element));

const serviceCatalog = document.querySelector("#serviceCatalog");
const serviceSearch = document.querySelector("#serviceSearch");
const serviceEmpty = document.querySelector("#serviceEmpty");
const serviceSortButtons = [document.querySelector("#serviceSortAsc"), document.querySelector("#serviceSortDesc")];

const updateServiceCatalog = (direction = "asc") => {
  const query = serviceSearch.value.trim().toLowerCase();
  const items = [...serviceCatalog.querySelectorAll(".service-item")];
  items.sort((a, b) => {
    const result = a.dataset.name.localeCompare(b.dataset.name);
    return direction === "desc" ? -result : result;
  });
  items.forEach((item) => {
    const matches = item.dataset.name.toLowerCase().includes(query);
    item.hidden = !matches;
    serviceCatalog.appendChild(item);
  });
  serviceEmpty.hidden = items.some((item) => !item.hidden);
};

serviceSearch.addEventListener("input", () => {
  const active = document.querySelector(".sort-button.active");
  updateServiceCatalog(active.id.endsWith("Desc") ? "desc" : "asc");
});
serviceSortButtons.forEach((button) => button.addEventListener("click", () => {
  serviceSortButtons.forEach((item) => item.classList.remove("active"));
  button.classList.add("active");
  updateServiceCatalog(button.id.endsWith("Desc") ? "desc" : "asc");
}));

const productCards = [...document.querySelectorAll(".product-card")];
const productTabs = document.querySelector(".product-tabs");
const productPrev = document.querySelector("#productPrev");
const productNext = document.querySelector("#productNext");
const productPageLabel = document.querySelector("#productPageLabel");
const productEmpty = document.createElement("p");
const productsPerPage = 8;
const productTagDefinitions = [
  ["tire", "All tires"],
  ["brand-new", "Brand-new tires"],
  ["surplus", "Surplus tires"],
  ["car", "Car tires"],
  ["motorcycle", "Motorcycle tires"],
  ["mags", "Mags"],
  ["wheels", "Wheels"],
  ["accessories", "Tire accessories"]
];
productTabs.innerHTML = productTagDefinitions.map(([filter, label], index) => `<button type="button" class="product-tab${index === 0 ? " active" : ""}" data-filter="${filter}">${label}</button>`).join("");
productEmpty.className = "product-empty";
productEmpty.textContent = "No listed items in this category yet. Message Orion for current availability.";
productEmpty.hidden = true;
document.querySelector("#productGrid").after(productEmpty);
productCards.forEach((card, index) => {
  card.dataset.tags = index < 6
    ? "tire car brand-new"
    : "mags wheels";
});
let productFilter = "tire";
let productPage = 1;

const renderProducts = () => {
  const visibleCards = productCards.filter((card) => card.dataset.tags.split(" ").includes(productFilter));
  const pageCount = Math.max(1, Math.ceil(visibleCards.length / productsPerPage));
  productPage = Math.min(productPage, pageCount);
  const firstCard = (productPage - 1) * productsPerPage;
  productCards.forEach((card) => {
    card.hidden = !visibleCards.slice(firstCard, firstCard + productsPerPage).includes(card);
  });
  productPrev.disabled = productPage === 1;
  productNext.disabled = productPage === pageCount;
  productPageLabel.textContent = `Page ${productPage} of ${pageCount}`;
  productEmpty.hidden = visibleCards.length > 0;
};

productTabs.querySelectorAll(".product-tab").forEach((tab) => tab.addEventListener("click", () => {
  productTabs.querySelectorAll(".product-tab").forEach((item) => item.classList.remove("active"));
  tab.classList.add("active");
  productFilter = tab.dataset.filter;
  productPage = 1;
  renderProducts();
}));
productPrev.addEventListener("click", () => { productPage -= 1; renderProducts(); });
productNext.addEventListener("click", () => { productPage += 1; renderProducts(); });
renderProducts();

document.querySelectorAll(".hero-product-tag").forEach((tag) => tag.addEventListener("click", () => {
  productTabs.querySelector(`[data-filter="${tag.dataset.filter}"]`)?.click();
}));

const shopfrontImage = document.querySelector(".about-visual img");
if (shopfrontImage) {
  const lightbox = document.createElement("div");
  lightbox.className = "image-lightbox";
  lightbox.innerHTML = `<div class="image-lightbox-panel" role="dialog" aria-modal="true" aria-label="Expanded shop image"><button class="image-lightbox-close" type="button" aria-label="Close image">×</button><img alt="${shopfrontImage.alt}"></div>`;
  lightbox.querySelector("img").src = shopfrontImage.src;
  document.body.appendChild(lightbox);

  const closeLightbox = () => {
    lightbox.classList.remove("open");
    document.body.classList.remove("lightbox-open");
  };
  const openLightbox = () => {
    lightbox.classList.add("open");
    document.body.classList.add("lightbox-open");
    lightbox.querySelector(".image-lightbox-close").focus();
  };

  shopfrontImage.classList.add("lightbox-trigger");
  shopfrontImage.tabIndex = 0;
  shopfrontImage.setAttribute("role", "button");
  shopfrontImage.setAttribute("aria-label", "View larger shop image");
  shopfrontImage.addEventListener("click", openLightbox);
  shopfrontImage.addEventListener("keydown", (event) => {
    if (event.key === "Enter" || event.key === " ") {
      event.preventDefault();
      openLightbox();
    }
  });
  lightbox.querySelector(".image-lightbox-close").addEventListener("click", closeLightbox);
  lightbox.addEventListener("click", (event) => {
    if (event.target === lightbox) closeLightbox();
  });
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && lightbox.classList.contains("open")) closeLightbox();
  });
}
