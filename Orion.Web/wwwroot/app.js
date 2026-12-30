const header = document.querySelector("#siteHeader");
const menuToggle = document.querySelector("#menuToggle");
const nav = document.querySelector("#siteNav");
const toast = document.querySelector("#toast");

document.querySelector("#year").textContent = new Date().getFullYear();

const laptopScreen = document.querySelector(".laptop-screen");
window.setInterval(() => {
  laptopScreen.classList.remove("flash");
  void laptopScreen.offsetWidth;
  laptopScreen.classList.add("flash");
}, 6500);

window.addEventListener("scroll", () => {
  header.classList.toggle("scrolled", window.scrollY > 30);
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

const revealObserver = new IntersectionObserver((entries) => {
  entries.forEach((entry) => {
    if (entry.isIntersecting) {
      entry.target.classList.add("visible");
      revealObserver.unobserve(entry.target);
    }
  });
}, { threshold: 0.12 });

document.querySelectorAll(".reveal").forEach((element) => revealObserver.observe(element));

document.querySelector("#contactForm").addEventListener("submit", (event) => {
  event.preventDefault();
  event.currentTarget.reset();
  toast.classList.add("show");
  window.setTimeout(() => toast.classList.remove("show"), 3600);
});
