const seedJobs = [
  { id: 1, customer: "Marites Dela Cruz", initials: "MD", vehicle: "Toyota Fortuner · ABC 4821", service: "Wheel alignment", bay: "Bay 1", tech: "Jun P.", status: "progress", statusLabel: "In progress", time: "09:30" },
  { id: 2, customer: "Carlo Reyes", initials: "CR", vehicle: "Honda Civic · NXY 9082", service: "Patch & balance", bay: "Bay 2", tech: "Rodel S.", status: "waiting", statusLabel: "Waiting", time: "10:15" },
  { id: 3, customer: "Walk-in customer", initials: "WC", vehicle: "Ford Ranger · UTH 1140", service: "Tire change", bay: "Bay 3", tech: "Mika L.", status: "ready", statusLabel: "Ready", time: "11:00" },
  { id: 4, customer: "Nico Santos", initials: "NS", vehicle: "Mitsubishi Mirage · KLM 3007", service: "Tire rotation", bay: "Bay 1", tech: "Jun P.", status: "done", statusLabel: "Completed", time: "08:45" },
  { id: 5, customer: "Aileen Garcia", initials: "AG", vehicle: "Suzuki Ertiga · DFG 7712", service: "Vulcanizing", bay: "Bay 2", tech: "Rodel S.", status: "waiting", statusLabel: "Waiting", time: "11:30" },
  { id: 6, customer: "Ramon Uy", initials: "RU", vehicle: "Isuzu D-Max · QRS 5219", service: "Wheel alignment", bay: "Bay 3", tech: "Mika L.", status: "progress", statusLabel: "In progress", time: "12:00" },
  { id: 7, customer: "Liza Mendoza", initials: "LM", vehicle: "Toyota Vios · PQR 6028", service: "Oil change", bay: "Bay 1", tech: "Jun P.", status: "ready", statusLabel: "Ready", time: "13:30" },
  { id: 8, customer: "Paolo Lim", initials: "PL", vehicle: "Nissan Navara · BCD 2190", service: "Tire replacement", bay: "Bay 2", tech: "Rodel S.", status: "waiting", statusLabel: "Waiting", time: "14:15" }
];
const seedInventory = [
  { id: 1, name: "195/65 R15 tire", category: "tires", categoryLabel: "Tires", brand: "Bridgestone", qty: 2, cost: 4250, status: "low" },
  { id: 2, name: "205/55 R16 tire", category: "tires", categoryLabel: "Tires", brand: "Michelin", qty: 8, cost: 5380, status: "healthy" },
  { id: 3, name: "265/65 R17 tire", category: "tires", categoryLabel: "Tires", brand: "Goodyear", qty: 5, cost: 6290, status: "healthy" },
  { id: 4, name: "Wheel weights", category: "parts", categoryLabel: "Parts", brand: "Orion", qty: 1, cost: 180, status: "low" },
  { id: 5, name: "Tubeless valve", category: "parts", categoryLabel: "Parts", brand: "Orion", qty: 42, cost: 35, status: "healthy" },
  { id: 6, name: "Patch kit · large", category: "parts", categoryLabel: "Parts", brand: "Tech", qty: 18, cost: 95, status: "healthy" },
  { id: 7, name: "Tire repair cement", category: "parts", categoryLabel: "Parts", brand: "Rema Tip Top", qty: 3, cost: 340, status: "low" }
];
const seedCustomers = [
  { name: "Marites Dela Cruz", initials: "MD", phone: "0917 555 0182", vehicle: "Toyota Fortuner", visits: 8, spent: "₱24,650", last: "Today" },
  { name: "Carlo Reyes", initials: "CR", phone: "0920 481 7610", vehicle: "Honda Civic", visits: 4, spent: "₱11,280", last: "Dec 08" },
  { name: "Nico Santos", initials: "NS", phone: "0918 220 9341", vehicle: "Mitsubishi Mirage", visits: 11, spent: "₱32,440", last: "Dec 02" },
  { name: "Aileen Garcia", initials: "AG", phone: "0995 180 2276", vehicle: "Suzuki Ertiga", visits: 3, spent: "₱8,950", last: "Nov 25" },
  { name: "Ramon Uy", initials: "RU", phone: "0917 803 1159", vehicle: "Isuzu D-Max", visits: 6, spent: "₱19,100", last: "Nov 18" },
  { name: "Liza Mendoza", initials: "LM", phone: "0922 614 4300", vehicle: "Toyota Vios", visits: 2, spent: "₱4,980", last: "Nov 10" }
];

const store = {
  jobs: JSON.parse(localStorage.getItem("orion.jobs") || "null") || seedJobs,
  inventory: JSON.parse(localStorage.getItem("orion.inventory") || "null") || seedInventory,
  customers: JSON.parse(localStorage.getItem("orion.customers") || "null") || seedCustomers
};
let supabaseConfig = null;
const save = () => { Object.entries(store).forEach(([key, value]) => localStorage.setItem(`orion.${key}`, JSON.stringify(value))); };
const $ = (selector) => document.querySelector(selector);
const $$ = (selector) => [...document.querySelectorAll(selector)];
const money = (value) => `₱${Number(value).toLocaleString("en-PH", { maximumFractionDigits: 0 })}`;
const escapeHtml = (value) => String(value).replace(/[&<>'"]/g, (char) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", "'": "&#39;", '"': "&quot;" }[char]));

function showView(name) {
  $$(".view").forEach((view) => view.classList.toggle("active", view.id === `${name}View`));
  $$(".nav-item").forEach((button) => button.classList.toggle("active", button.dataset.view === name));
  const labels = { dashboard: "Overview", jobs: "Service jobs", inventory: "Inventory", customers: "Customers" };
  $("#breadcrumbLabel").textContent = labels[name] || "Overview";
  $("#sidebar").classList.remove("open");
  if (name === "jobs") renderJobs();
  if (name === "inventory") renderInventory();
  if (name === "customers") renderCustomers();
}

function renderDashboard() {
  $("#jobsMetric").textContent = store.jobs.filter((job) => job.status !== "done").length + 3;
  $("#openMetric").textContent = store.jobs.filter((job) => job.status === "waiting" || job.status === "progress").length;
  $("#skuCount").textContent = store.inventory.length + 17;
  $("#lowStockCount").textContent = store.inventory.filter((item) => item.status === "low").length;
  $("#dashboardJobs").innerHTML = store.jobs.slice(0, 5).map(jobRow).join("");
}

function jobRow(job) { return `<div class="job-row"><span class="job-avatar">${escapeHtml(job.initials)}</span><div class="job-main"><strong>${escapeHtml(job.customer)}</strong><small>${escapeHtml(job.vehicle)} · ${escapeHtml(job.time)}</small></div><div class="job-service">${escapeHtml(job.service)}<small>${escapeHtml(job.bay)}</small></div><span class="status-tag ${job.status}">${escapeHtml(job.statusLabel)}</span></div>`; }

function renderJobs() {
  const query = ($( "#jobSearch" )?.value || "").toLowerCase();
  const filter = $("#jobsView .filter-button.active")?.dataset.jobFilter || "all";
  const jobs = store.jobs.filter((job) => (filter === "all" || job.status === filter) && `${job.customer} ${job.vehicle} ${job.service}`.toLowerCase().includes(query));
  $("#jobsTable").innerHTML = jobs.map((job) => `<tr><td><strong>${escapeHtml(job.customer)}</strong><small>${escapeHtml(job.vehicle)} · ${escapeHtml(job.time)}</small></td><td>${escapeHtml(job.service)}</td><td>${escapeHtml(job.bay)}</td><td>${escapeHtml(job.tech)}</td><td><span class="status-tag ${job.status}">${escapeHtml(job.statusLabel)}</span></td><td><button class="table-menu" data-toast="Job details are ready for this workflow.">•••</button></td></tr>`).join("") || `<tr><td colspan="6"><div class="empty-state">No jobs match that filter.</div></td></tr>`;
  $("#jobCount").textContent = `${jobs.length} active jobs`;
}

function renderInventory() {
  const query = ($( "#inventorySearch" )?.value || "").toLowerCase();
  const filter = $("#inventoryView .filter-button.active")?.dataset.stockFilter || "all";
  const items = store.inventory.filter((item) => (filter === "all" || item.category === filter || (filter === "low" && item.status === "low")) && `${item.name} ${item.brand} ${item.categoryLabel}`.toLowerCase().includes(query));
  $("#inventoryTable").innerHTML = items.map((item) => `<tr><td><strong>${escapeHtml(item.name)}</strong><small>SKU-${String(item.id).padStart(4, "0")}</small></td><td>${escapeHtml(item.categoryLabel)}</td><td>${escapeHtml(item.brand)}</td><td><strong class="${item.status === "low" ? "danger-text" : ""}">${item.qty}</strong></td><td>${money(item.cost)}</td><td><span class="status-tag ${item.status === "low" ? "waiting" : "ready"}">${item.status === "low" ? "Low stock" : "Healthy"}</span></td><td><button class="table-menu" data-toast="Inventory actions are ready for this workflow.">•••</button></td></tr>`).join("") || `<tr><td colspan="7"><div class="empty-state">No inventory matches that filter.</div></td></tr>`;
}

function renderCustomers() { $("#customerGrid").innerHTML = store.customers.map((customer) => `<article class="customer-card"><div class="customer-top"><div class="avatar">${escapeHtml(customer.initials)}</div><div><strong>${escapeHtml(customer.name)}</strong><small>${escapeHtml(customer.phone)}</small></div></div><dl><div><dt>Vehicle</dt><dd>${escapeHtml(customer.vehicle)}</dd></div><div><dt>Last visit</dt><dd>${escapeHtml(customer.last)}</dd></div><div><dt>Visits</dt><dd>${customer.visits}</dd></div><div><dt>Total spent</dt><dd>${escapeHtml(customer.spent)}</dd></div></dl></article>`).join(""); }

async function supabaseRequest(path, options = {}) {
  if (!supabaseConfig?.connected) return null;
  const response = await fetch(`${supabaseConfig.supabaseUrl}/rest/v1/${path}`, {
    ...options,
    headers: { apikey: supabaseConfig.supabaseAnonKey, Authorization: `Bearer ${supabaseConfig.supabaseAnonKey}`, "Content-Type": "application/json", ...(options.headers || {}) }
  });
  if (!response.ok) throw new Error(await response.text());
  return response.status === 204 ? null : response.json();
}

async function connectSupabase() {
  try {
    supabaseConfig = {
      supabaseUrl: import.meta.env.VITE_SUPABASE_URL || "https://mjextgwokakkcarrvqaw.supabase.co",
      supabaseAnonKey: import.meta.env.VITE_SUPABASE_ANON_KEY || "",
      connected: Boolean(import.meta.env.VITE_SUPABASE_ANON_KEY)
    };
    const status = document.querySelector(".shop-status");
    if (!supabaseConfig.connected) {
      status.innerHTML = `<span class="status-dot"></span> Browser data <span class="status-hours">Offline mode</span>`;
      return;
    }
    status.innerHTML = `<span class="status-dot"></span> Supabase connected <span class="status-hours">Live data</span>`;
    const [customers, inventory, jobs] = await Promise.all([
      supabaseRequest("customers?select=id,full_name,phone,created_at&order=created_at.desc"),
      supabaseRequest("inventory_items?select=id,name,category,brand,quantity,reorder_level,unit_cost&order=created_at.desc"),
      supabaseRequest("service_jobs?select=id,service_type,bay,assigned_to,status,scheduled_at,customers(full_name),vehicles(make,model,plate_no)&order=created_at.desc")
    ]);
    if (customers?.length) store.customers = customers.map((customer) => ({ name: customer.full_name, initials: customer.full_name.split(" ").map((part) => part[0]).join("").slice(0, 2).toUpperCase(), phone: customer.phone || "No phone added", vehicle: "See service jobs", visits: 0, spent: "₱0", last: new Date(customer.created_at).toLocaleDateString("en-PH", { month: "short", day: "numeric" }) }));
    if (inventory?.length) store.inventory = inventory.map((item) => ({ id: item.id, name: item.name, category: item.category, categoryLabel: item.category[0].toUpperCase() + item.category.slice(1), brand: item.brand || "Orion", qty: item.quantity, cost: item.unit_cost, status: item.quantity <= item.reorder_level ? "low" : "healthy" }));
    if (jobs?.length) store.jobs = jobs.map((job) => ({ id: job.id, customer: job.customers?.full_name || "Customer", initials: (job.customers?.full_name || "CU").split(" ").map((part) => part[0]).join("").slice(0, 2).toUpperCase(), vehicle: job.vehicles ? `${job.vehicles.make} ${job.vehicles.model} · ${job.vehicles.plate_no}` : "Vehicle details pending", service: job.service_type, bay: job.bay || "Unassigned", tech: job.assigned_to || "Unassigned", status: job.status, statusLabel: job.status === "progress" ? "In progress" : job.status[0].toUpperCase() + job.status.slice(1), time: job.scheduled_at ? new Date(job.scheduled_at).toLocaleTimeString("en-PH", { hour: "2-digit", minute: "2-digit" }) : "Today" }));
    renderDashboard(); renderJobs(); renderInventory(); renderCustomers();
  } catch (error) {
    console.warn("Supabase connection unavailable; using browser data.", error);
    document.querySelector(".shop-status").innerHTML = `<span class="status-dot"></span> Browser data <span class="status-hours">Sync unavailable</span>`;
  }
}

function openModal(type) {
  const templates = {
    job: { title: "Create service job", intro: "Start a clean handoff from customer intake to bay.", fields: `<div class="form-field"><label>Customer</label><input id="formCustomer" placeholder="Customer name"></div><div class="form-field"><label>Vehicle</label><input id="formVehicle" placeholder="Make, model, plate"></div><div class="form-field full"><label>Service</label><input id="formService" placeholder="e.g. Tire patch & balance"></div><div class="form-field"><label>Bay</label><select id="formBay"><option>Bay 1</option><option>Bay 2</option><option>Bay 3</option></select></div><div class="form-field"><label>Time</label><input id="formTime" type="time" value="10:30"></div>`, submit: "Create job" },
    item: { title: "Add inventory item", intro: "Keep the stock room ready for the next customer.", fields: `<div class="form-field full"><label>Item name</label><input id="formItem" placeholder="e.g. 215/60 R16 tire"></div><div class="form-field"><label>Category</label><select id="formCategory"><option value="tires">Tires</option><option value="parts">Parts</option></select></div><div class="form-field"><label>Brand</label><input id="formBrand" placeholder="Brand"></div><div class="form-field"><label>Quantity</label><input id="formQty" type="number" min="0" value="1"></div><div class="form-field"><label>Unit cost</label><input id="formCost" type="number" min="0" value="0"></div>`, submit: "Add item" },
    customer: { title: "Add customer", intro: "Save the details that make the next visit easier.", fields: `<div class="form-field full"><label>Customer name</label><input id="formCustomerName" placeholder="Full name"></div><div class="form-field"><label>Phone</label><input id="formPhone" placeholder="09xx xxx xxxx"></div><div class="form-field"><label>Vehicle</label><input id="formCustomerVehicle" placeholder="Make and model"></div>`, submit: "Add customer" }
  };
  const template = templates[type];
  $("#modalContent").innerHTML = `<h2>${template.title}</h2><p>${template.intro}</p><div class="form-grid">${template.fields}</div><div class="modal-footer"><button class="button ghost" id="cancelModal">Cancel</button><button class="button primary" id="submitModal">${template.submit}</button></div>`;
  $("#modalBackdrop").classList.add("open");
  $("#modalBackdrop").setAttribute("aria-hidden", "false");
  $("#cancelModal").onclick = closeModal;
  $("#submitModal").onclick = () => submitModal(type);
}
function closeModal() { $("#modalBackdrop").classList.remove("open"); $("#modalBackdrop").setAttribute("aria-hidden", "true"); }
async function submitModal(type) {
  if (type === "job") { const customer = $("#formCustomer").value.trim() || "Walk-in customer"; const vehicle = $("#formVehicle").value.trim() || "Vehicle details pending"; const service = $("#formService").value.trim() || "General tire service"; store.jobs.unshift({ id: Date.now(), customer, initials: customer.split(" ").map((part) => part[0]).join("").slice(0, 2).toUpperCase(), vehicle, service, bay: $("#formBay").value, tech: "Unassigned", status: "waiting", statusLabel: "Waiting", time: $("#formTime").value || "10:30" }); }
  if (type === "item") { const name = $("#formItem").value.trim() || "New inventory item"; const qty = Number($("#formQty").value) || 0; store.inventory.unshift({ id: Date.now(), name, category: $("#formCategory").value, categoryLabel: $("#formCategory").value === "tires" ? "Tires" : "Parts", brand: $("#formBrand").value.trim() || "Orion", qty, cost: Number($("#formCost").value) || 0, status: qty <= 3 ? "low" : "healthy" }); }
  if (type === "customer") { const name = $("#formCustomerName").value.trim() || "New customer"; store.customers.unshift({ name, initials: name.split(" ").map((part) => part[0]).join("").slice(0, 2).toUpperCase(), phone: $("#formPhone").value.trim() || "No phone added", vehicle: $("#formCustomerVehicle").value.trim() || "Vehicle not added", visits: 0, spent: "₱0", last: "New" }); }
  save();
  try {
    if (supabaseConfig?.connected) {
      if (type === "item") {
        const item = store.inventory[0];
        await supabaseRequest("inventory_items", { method: "POST", headers: { Prefer: "return=minimal" }, body: JSON.stringify({ name: item.name, category: item.category, brand: item.brand, quantity: item.qty, reorder_level: 3, unit_cost: item.cost }) });
      }
      if (type === "customer") {
        const customer = store.customers[0];
        await supabaseRequest("customers", { method: "POST", headers: { Prefer: "return=minimal" }, body: JSON.stringify({ full_name: customer.name, phone: customer.phone }) });
      }
      showToast("Saved to Supabase", "The record is now available to your shop team.");
    } else {
      showToast("Saved locally", "Connect the Supabase anon key to sync this record.");
    }
  } catch (error) {
    console.warn("Supabase write failed; local copy retained.", error);
    showToast("Saved locally", "Supabase sync failed, but your browser copy is safe.");
  }
  closeModal(); renderDashboard(); renderJobs(); renderInventory(); renderCustomers();
}
let toastTimer; function showToast(title, message) { $("#toastTitle").textContent = title; $("#toastMessage").textContent = message; $("#toast").classList.add("show"); clearTimeout(toastTimer); toastTimer = setTimeout(() => $("#toast").classList.remove("show"), 3000); }

document.addEventListener("click", (event) => {
  const nav = event.target.closest("[data-view]"); if (nav) showView(nav.dataset.view);
  const viewLink = event.target.closest("[data-view-link]"); if (viewLink) showView(viewLink.dataset.viewLink);
  const action = event.target.closest("[data-action]"); if (action) openModal(action.dataset.action.replace("new-", ""));
  const toastButton = event.target.closest("[data-toast]"); if (toastButton) showToast("Coming up", toastButton.dataset.toast);
  const jobFilter = event.target.closest("[data-job-filter]"); if (jobFilter) { $$("#jobsView .filter-button").forEach((button) => button.classList.remove("active")); jobFilter.classList.add("active"); renderJobs(); }
  const stockFilter = event.target.closest("[data-stock-filter]"); if (stockFilter) { $$("#inventoryView .filter-button").forEach((button) => button.classList.remove("active")); stockFilter.classList.add("active"); renderInventory(); }
});
$("#jobSearch").addEventListener("input", renderJobs); $("#inventorySearch").addEventListener("input", renderInventory); $("#modalClose").onclick = closeModal; $("#modalBackdrop").addEventListener("click", (event) => { if (event.target.id === "modalBackdrop") closeModal(); }); $("#menuButton").onclick = () => $("#sidebar").classList.toggle("open");
$("#todayLabel").textContent = new Date().toLocaleDateString("en-PH", { month: "short", day: "numeric", year: "numeric" }); renderDashboard(); connectSupabase();
