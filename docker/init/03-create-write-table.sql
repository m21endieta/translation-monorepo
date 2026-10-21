\c translations_write

CREATE TABLE languages (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  code varchar(10) NOT NULL UNIQUE,
  flag varchar(20)
);

CREATE TABLE apps (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  code varchar(10) NOT NULL UNIQUE,
  name varchar(255) NOT NULL UNIQUE,
  icon varchar(255)
);


CREATE TABLE translation_keys (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  key varchar(255) NOT NULL UNIQUE
);


CREATE TABLE app_keys (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  app_id UUID NOT NULL,
  key_id UUID NOT NULL
);

CREATE TABLE translations (
  key_id UUID PRIMARY KEY,
  es_ES text,
  en_US text
);

CREATE TABLE events (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  event_name varchar(255) NOT NULL,
  event_type varchar(255) NOT NULL,
  occurred_on timestamptz NOT NULL,
  processed_on timestamptz,
  payload jsonb NOT NULL DEFAULT '{}'::jsonb,
  error text
);

INSERT INTO languages (code, flag) VALUES ('es_ES', '🇪🇸'), ('en_US', '🇺🇸');
