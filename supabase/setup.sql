-- Supabase setup for the demo identity-card app
-- Run this entire script in Supabase Dashboard > SQL Editor > New query.
-- Demo use only. Do not store government ID numbers or sensitive personal data.

create table if not exists public.demo_cards (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null references auth.users(id) on delete cascade,
  card_number text not null,
  full_name text not null,
  organization text,
  job_title text,
  issue_date date,
  expiry_date date,
  photo_path text,
  created_at timestamptz not null default now(),
  updated_at timestamptz not null default now(),
  unique (user_id, card_number)
);

-- Explicit Data API privileges: signed-in users only. RLS below limits them to their own rows.
grant usage on schema public to authenticated;
revoke all on table public.demo_cards from anon;
grant select, insert, update, delete on table public.demo_cards to authenticated;

alter table public.demo_cards enable row level security;

drop policy if exists "Users read their own demo cards" on public.demo_cards;
create policy "Users read their own demo cards"
on public.demo_cards for select to authenticated
using (auth.uid() = user_id);

drop policy if exists "Users add their own demo cards" on public.demo_cards;
create policy "Users add their own demo cards"
on public.demo_cards for insert to authenticated
with check (auth.uid() = user_id);

drop policy if exists "Users update their own demo cards" on public.demo_cards;
create policy "Users update their own demo cards"
on public.demo_cards for update to authenticated
using (auth.uid() = user_id)
with check (auth.uid() = user_id);

drop policy if exists "Users delete their own demo cards" on public.demo_cards;
create policy "Users delete their own demo cards"
on public.demo_cards for delete to authenticated
using (auth.uid() = user_id);

insert into storage.buckets (id, name, public, file_size_limit, allowed_mime_types)
values ('card-photos', 'card-photos', false, 2097152, array['image/jpeg','image/png','image/webp'])
on conflict (id) do update set public = false, file_size_limit = 2097152,
  allowed_mime_types = array['image/jpeg','image/png','image/webp'];

drop policy if exists "Users read own card photos" on storage.objects;
create policy "Users read own card photos"
on storage.objects for select to authenticated
using (bucket_id = 'card-photos' and (storage.foldername(name))[1] = auth.uid()::text);

drop policy if exists "Users upload own card photos" on storage.objects;
create policy "Users upload own card photos"
on storage.objects for insert to authenticated
with check (bucket_id = 'card-photos' and (storage.foldername(name))[1] = auth.uid()::text);

drop policy if exists "Users update own card photos" on storage.objects;
create policy "Users update own card photos"
on storage.objects for update to authenticated
using (bucket_id = 'card-photos' and (storage.foldername(name))[1] = auth.uid()::text)
with check (bucket_id = 'card-photos' and (storage.foldername(name))[1] = auth.uid()::text);

drop policy if exists "Users delete own card photos" on storage.objects;
create policy "Users delete own card photos"
on storage.objects for delete to authenticated
using (bucket_id = 'card-photos' and (storage.foldername(name))[1] = auth.uid()::text);
