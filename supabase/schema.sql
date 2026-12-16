create extension if not exists pgcrypto;

create table if not exists public.customers (
  id uuid primary key default gen_random_uuid(),
  full_name text not null,
  phone text,
  created_at timestamptz not null default now()
);

create table if not exists public.vehicles (
  id uuid primary key default gen_random_uuid(),
  customer_id uuid not null references public.customers(id) on delete cascade,
  plate_no text not null,
  make text not null,
  model text not null,
  year smallint,
  created_at timestamptz not null default now()
);

create table if not exists public.service_jobs (
  id uuid primary key default gen_random_uuid(),
  customer_id uuid not null references public.customers(id) on delete restrict,
  vehicle_id uuid references public.vehicles(id) on delete restrict,
  service_type text not null,
  bay text,
  assigned_to text,
  status text not null default 'waiting' check (status in ('waiting', 'progress', 'ready', 'done', 'cancelled')),
  scheduled_at timestamptz,
  notes text,
  created_at timestamptz not null default now()
);

create table if not exists public.inventory_items (
  id uuid primary key default gen_random_uuid(),
  name text not null,
  category text not null check (category in ('tires', 'parts', 'supplies')),
  brand text,
  quantity integer not null default 0 check (quantity >= 0),
  reorder_level integer not null default 3 check (reorder_level >= 0),
  unit_cost numeric(12,2) not null default 0 check (unit_cost >= 0),
  created_at timestamptz not null default now()
);

create table if not exists public.service_job_items (
  service_job_id uuid not null references public.service_jobs(id) on delete cascade,
  inventory_item_id uuid not null references public.inventory_items(id) on delete restrict,
  quantity integer not null default 1 check (quantity > 0),
  primary key (service_job_id, inventory_item_id)
);

create index if not exists vehicles_customer_id_idx on public.vehicles(customer_id);
create index if not exists service_jobs_customer_id_idx on public.service_jobs(customer_id);
create index if not exists service_jobs_vehicle_id_idx on public.service_jobs(vehicle_id);
create index if not exists service_jobs_status_idx on public.service_jobs(status);
create index if not exists inventory_items_category_idx on public.inventory_items(category);

alter table public.customers enable row level security;
alter table public.vehicles enable row level security;
alter table public.service_jobs enable row level security;
alter table public.inventory_items enable row level security;
alter table public.service_job_items enable row level security;

create policy "authenticated users can manage customers" on public.customers for all to authenticated using (true) with check (true);
create policy "authenticated users can manage vehicles" on public.vehicles for all to authenticated using (true) with check (true);
create policy "authenticated users can manage service jobs" on public.service_jobs for all to authenticated using (true) with check (true);
create policy "authenticated users can manage inventory" on public.inventory_items for all to authenticated using (true) with check (true);
create policy "authenticated users can manage job items" on public.service_job_items for all to authenticated using (true) with check (true);
