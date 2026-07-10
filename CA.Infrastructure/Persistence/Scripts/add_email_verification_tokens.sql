create table if not exists email_verification_tokens (
    "Id" uuid not null,
    "AccountId" uuid not null,
    "TokenHash" character varying(128) not null,
    "ExpiresAtUtc" timestamp with time zone not null,
    "VerifiedAtUtc" timestamp with time zone null,
    constraint "PK_email_verification_tokens" primary key ("Id"),
    constraint "FK_email_verification_tokens_accounts_AccountId" foreign key ("AccountId") references accounts ("Id") on delete cascade
);

create unique index if not exists "IX_email_verification_tokens_TokenHash"
    on email_verification_tokens ("TokenHash");

create index if not exists "IX_email_verification_tokens_AccountId_ExpiresAtUtc"
    on email_verification_tokens ("AccountId", "ExpiresAtUtc");
