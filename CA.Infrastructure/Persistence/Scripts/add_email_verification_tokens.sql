create table if not exists email_verification_tokens (
    "Id" uuid not null,
    "UserId" uuid not null,
    "TokenHash" character varying(128) not null,
    "ExpiresAtUtc" timestamp with time zone not null,
    "VerifiedAtUtc" timestamp with time zone null,
    constraint "PK_email_verification_tokens" primary key ("Id"),
    constraint "FK_email_verification_tokens_users_UserId" foreign key ("UserId") references users ("Id") on delete cascade
);

create unique index if not exists "IX_email_verification_tokens_TokenHash"
    on email_verification_tokens ("TokenHash");

create index if not exists "IX_email_verification_tokens_UserId_ExpiresAtUtc"
    on email_verification_tokens ("UserId", "ExpiresAtUtc");
