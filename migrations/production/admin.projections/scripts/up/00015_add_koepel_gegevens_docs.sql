CREATE TABLE IF NOT EXISTS public.mt_doc_koepelgegevensdocument (
    id                  varchar                     NOT NULL,
    data                jsonb                       NOT NULL,
    mt_last_modified    timestamp with time zone    NULL DEFAULT (transaction_timestamp()),
    mt_dotnet_type      varchar                     NULL,
    mt_version          bigint                      NOT NULL DEFAULT 0,
CONSTRAINT pkey_mt_doc_koepelgegevensdocument_id PRIMARY KEY (id)
);
CREATE TABLE IF NOT EXISTS public.mt_doc_koepelrelatiedocument (
    id                  varchar                     NOT NULL,
    data                jsonb                       NOT NULL,
    mt_last_modified    timestamp with time zone    NULL DEFAULT (transaction_timestamp()),
    mt_dotnet_type      varchar                     NULL,
    mt_version          bigint                      NOT NULL DEFAULT 0,
CONSTRAINT pkey_mt_doc_koepelrelatiedocument_id PRIMARY KEY (id)
);

CREATE INDEX mt_doc_koepelrelatiedocument_idx_koepel_v_code ON public.mt_doc_koepelrelatiedocument USING btree ((data ->> 'KoepelVCode'));

CREATE INDEX mt_doc_koepelrelatiedocument_idx_v_code ON public.mt_doc_koepelrelatiedocument USING btree ((data ->> 'VCode'));
