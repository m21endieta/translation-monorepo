\c translations_read

CREATE TABLE translations (
  app_id UUID NOT NULL,
  app_code varchar(10) NOT NULL,
  app_name varchar(255) NOT NULL,
  app_icon varchar(255),
  language_id UUID NOT NULL,
  language_code varchar(10) NOT NULL,
  language_flag varchar(20),
  translations jsonb NOT NULL DEFAULT '{}'::jsonb,  PRIMARY KEY (app_code, language_code)
);
