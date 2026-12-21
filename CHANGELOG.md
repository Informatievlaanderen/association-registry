# [8.353.0](https://github.com/informatievlaanderen/association-registry/compare/v8.352.1...v8.353.0) (2026-12-21)


### Bug Fixes

* or-3307 also check on gestopt for gets with vr namens ([3abd30b](https://github.com/informatievlaanderen/association-registry/commit/3abd30bef2aec6a8225db53ea8ccd078202fafdc))
* or-3307 dont rely on projections for vr namens auth on gets ([1e15007](https://github.com/informatievlaanderen/association-registry/commit/1e15007ef6eec84c708c380fab89d99c82b135f4))


### Features

* or-3307 add postman tests ([d43f2d1](https://github.com/informatievlaanderen/association-registry/commit/d43f2d172bb8606a5946283f79397fbba4668345))
* or-3307 remove privacy verklaring from koepels ([bcc57df](https://github.com/informatievlaanderen/association-registry/commit/bcc57dfb37ba0ce485be4054e7caed800d0d482c))
* or-3307 set vr namens on registreer kbo vereniging ([04daec0](https://github.com/informatievlaanderen/association-registry/commit/04daec0f9075cbebb15b5281dfe0841f2fa8b55c))

## [8.352.1](https://github.com/informatievlaanderen/association-registry/compare/v8.352.0...v8.352.1) (2026-12-10)


### Bug Fixes

* or-3307 change 400 for vr namens to 403 ([978050a](https://github.com/informatievlaanderen/association-registry/commit/978050a3ccf56c1daea1a854d63f7edfabfe74d3))

# [8.352.0](https://github.com/informatievlaanderen/association-registry/compare/v8.351.0...v8.352.0) (2026-12-09)


### Bug Fixes

* or-3868 use 403 instead of 400 when vr namens is not authorized ([c6c0bdb](https://github.com/informatievlaanderen/association-registry/commit/c6c0bdb3c1cf2dfc2f8d9991608290494dd45c88))


### Features

* or-3307 get leden and sub from koepel ([7ad92b7](https://github.com/informatievlaanderen/association-registry/commit/7ad92b7ab572db57d4bb9ffb6d1d376e99c58b8a))
* or-3808 authorize read endpoints with vr namens for koepels ([867a71d](https://github.com/informatievlaanderen/association-registry/commit/867a71d98adc7e6099d77bf11f8293665e362dbc))
* or-3868 add extra rules for wijzig llid & sub ([bfbda2b](https://github.com/informatievlaanderen/association-registry/commit/bfbda2bba22e726a78c8e0ef3ffa3472a1e8714a))

# [8.351.0](https://github.com/informatievlaanderen/association-registry/compare/v8.350.0...v8.351.0) (2026-12-08)


### Bug Fixes

* or-3868 make wolverine queues names shorter ([e68cab1](https://github.com/informatievlaanderen/association-registry/commit/e68cab14ec91d867aacd88e2f3d206fe1a417c64))
* or-3868 remove unused controller tags from swagger docs ([a3d3e6f](https://github.com/informatievlaanderen/association-registry/commit/a3d3e6f50d132c7b2538bb643705e3c71babc637))


### Features

* or-3307 ativeer of verloop lidmaatschappen ([c57e74c](https://github.com/informatievlaanderen/association-registry/commit/c57e74c8008d668aa14df9a125345c6b983b69ab))
* or-3806 add vr namens to registratie vzer ([ef25404](https://github.com/informatievlaanderen/association-registry/commit/ef2540492057f5a013c2856f84fcd54ce5778932))
* or-3806 registreren met vr-namens en wijzigen sub met vr namens ([69058bf](https://github.com/informatievlaanderen/association-registry/commit/69058bfdab0516b3c5bcc2e51b206e12ac924eb3))
* or-3809 allow koepel to edit on his lids or subs ([3830cc5](https://github.com/informatievlaanderen/association-registry/commit/3830cc5f548c6e76283b74a0a516cced573a3dac))
* or-3809 set vr namens in historiek ([63453aa](https://github.com/informatievlaanderen/association-registry/commit/63453aa4a77de0f7afb763c6014dfdb79994e9c5))
* or-3868 add koepelstatus onbekend and require an identified koepel ([be34677](https://github.com/informatievlaanderen/association-registry/commit/be34677f2d7c3c33716968cb56c1277998980aeb))

# [8.350.0](https://github.com/informatievlaanderen/association-registry/compare/v8.349.0...v8.350.0) (2026-11-26)


### Bug Fixes

* or-3805 use afhandeldatum instead of specific state of relatieaanvraag ([140712b](https://github.com/informatievlaanderen/association-registry/commit/140712ba8f0ed716eb749b02861b4aa68de1ad3f))
* or-3815 change afhandeldatum in projection to nullable string ([1c291e7](https://github.com/informatievlaanderen/association-registry/commit/1c291e72565bbd34e7bd38e9e7cef885539f365a))
* or-3815 set verval relatie aanvraag datum correct ([3166206](https://github.com/informatievlaanderen/association-registry/commit/316620608d46a0bca2e56bfc995cdf666585814e))


### Features

* or-3815 verval relatie aanvraag ([5011c6a](https://github.com/informatievlaanderen/association-registry/commit/5011c6a1ecfa02dc764e95ef0eb20351aa1a590c))

# [8.349.0](https://github.com/informatievlaanderen/association-registry/compare/v8.348.0...v8.349.0) (2026-11-25)


### Features

* or-3805 bevestig relatie aanvraag ([5ea7a6d](https://github.com/informatievlaanderen/association-registry/commit/5ea7a6d216dad71ac6b1c0780757ef60914c155a))
* or-3805 trek relatie aanvraag in ([caafd78](https://github.com/informatievlaanderen/association-registry/commit/caafd7884148fc30ec69be516c14691facfdd35a))
* or-3805 weiger relatie aanvraag ([47395db](https://github.com/informatievlaanderen/association-registry/commit/47395db2711271d053ae60012b832f7740e769fe))

# [8.348.0](https://github.com/informatievlaanderen/association-registry/compare/v8.347.0...v8.348.0) (2026-11-24)


### Bug Fixes

* or-3800 make koepelstatus case insensitive ([903b6b4](https://github.com/informatievlaanderen/association-registry/commit/903b6b44d166d22642bfb013774d7125730c41bf))


### Features

* or-3800 add postman scenario for koepels ([cb8aa34](https://github.com/informatievlaanderen/association-registry/commit/cb8aa3441361d4394809819de6bf02d8f9ac09b9))
* or-3800 implement wijzig koepelgegevens ([4da0528](https://github.com/informatievlaanderen/association-registry/commit/4da05285b9dd03706b3a150e844c7c537f9b849d))
* or-3802 dien relatie aanvraag in ([c58b1f5](https://github.com/informatievlaanderen/association-registry/commit/c58b1f5f9bfa4f125f26f02da395661001c3c362))

# [8.347.0](https://github.com/informatievlaanderen/association-registry/compare/v8.346.0...v8.347.0) (2026-11-18)


### Bug Fixes

* or-3775 add wolverine runtime compilation package ([10d0e3a](https://github.com/informatievlaanderen/association-registry/commit/10d0e3a2200992d25e38cac49442b486d3a25254))
* or-3775 align marten 9.14.0 with wolverine 6.17.0 ([4dd6593](https://github.com/informatievlaanderen/association-registry/commit/4dd65934464aa0d422f5d00eda7f4753b4634a39))
* or-3775 archive stream in a separate commit from its archived event ([e5efab1](https://github.com/informatievlaanderen/association-registry/commit/e5efab181b6712ada1830e42e2d51379c73dabdf))
* or-3775 generate marten 9 migration scripts from weasel ([5560669](https://github.com/informatievlaanderen/association-registry/commit/5560669f23be12be12900573255073c154eebf71))
* or-3775 make admin api queries async for marten 9 ([f58a6c3](https://github.com/informatievlaanderen/association-registry/commit/f58a6c309e7e2df1c730b44f5c912f3020bd5cd4))
* or-3775 set batch size to 1 on beheer event projections ([b4cdfbc](https://github.com/informatievlaanderen/association-registry/commit/b4cdfbcd7eb12d88464e1869a0d7f911ed1ce483))
* or-3775 set batch size to 1 on publiek detail projection ([ac7c012](https://github.com/informatievlaanderen/association-registry/commit/ac7c0126585229f3c35d1563f062e6c27b5f8067))
* or-3775 upgrade marten to 9.13.0 and wolverine to 6.0.0 to resolve cves ([7af038b](https://github.com/informatievlaanderen/association-registry/commit/7af038bbc8c3e1219581be6b377a12050f1312d2))
* or-3775 upgrade scriban to 7.2.2 to resolve cves ([8c6c292](https://github.com/informatievlaanderen/association-registry/commit/8c6c2921c68da3151f776eed9f7d41bf00eeee94))
* or-3775 use net10 base images in dockerfiles ([93c3f8f](https://github.com/informatievlaanderen/association-registry/commit/93c3f8fb10850e563339155edb2e8d73a1504da6))
* or-3778 set dotnet tools to higher version ([ed95727](https://github.com/informatievlaanderen/association-registry/commit/ed95727f03d3b9ff545507c7f74ef8fd059f2113))
* or-3790 dont allow html for vertegenwoordigers ([d109df0](https://github.com/informatievlaanderen/association-registry/commit/d109df09aea73e18207b1b2a16bc2cd5cf536c95))
* or-3790 dont allow maatschappelijke zetels locations when registering vzers ([1e4e3ad](https://github.com/informatievlaanderen/association-registry/commit/1e4e3addf27775e04c3e0a31825970991dcc65c4))
* or-3790 fix concurrency issue when querying persons ([33f9e52](https://github.com/informatievlaanderen/association-registry/commit/33f9e52248c23e68a90f09d847090523e52b3142))
* or-3790 keep relatie and details of subvereniging when only one of them changes ([aa61c09](https://github.com/informatievlaanderen/association-registry/commit/aa61c09c68df80e010b28aa547cb56d5bf82c966))


### Features

* or-3775 migrate event store schema to marten 9 ([3819a5b](https://github.com/informatievlaanderen/association-registry/commit/3819a5bcf73764bb71ef249d7426f6ae74f0c241))
* or-3775 widen document revisions to bigint for marten 9 ([372083c](https://github.com/informatievlaanderen/association-registry/commit/372083c75de03b0c30661d4eeeed6bbe186aebe2))
* or-3790 add skill file to create postman tests ([9099bad](https://github.com/informatievlaanderen/association-registry/commit/9099bad42b07c429f6e6343c505bbfa290a703be))
* or-3790 change scripts to generate postman tests ([52b6f8e](https://github.com/informatievlaanderen/association-registry/commit/52b6f8eb59d4add4dc66fdb19277741895d888f8))

# [8.346.0](https://github.com/informatievlaanderen/association-registry/compare/v8.345.0...v8.346.0) (2026-11-10)


### Bug Fixes

* or-3790 compare titularissen of bankrekening in a different way ([21b723a](https://github.com/informatievlaanderen/association-registry/commit/21b723abd26208f6ce73eeb59f216b5ba5f2e2c0))
* or-3790 set client id for local dev testing ([6282fb0](https://github.com/informatievlaanderen/association-registry/commit/6282fb036e8fe7fb36fcd017ef3336b6adfe2033))


### Features

* or-3317 dont use persoonsgegevens for gedupliceerd or nietovergenomen for merge ([8ec22ca](https://github.com/informatievlaanderen/association-registry/commit/8ec22ca5dc8708c84abbdd6cad56033d152fc57f))
* or-3550 merge basisgegevens ([4b4f953](https://github.com/informatievlaanderen/association-registry/commit/4b4f9531b12c61b9a9e1d10ab2ba57d72b877f54))
* or-3551 merge werkingsgebieden and hoofdactiviteiten ([8ef539d](https://github.com/informatievlaanderen/association-registry/commit/8ef539d3d299a244c0a54be05a4d7c0409c7fdcc))
* or-3552 merge contactgegevens ([e89d5eb](https://github.com/informatievlaanderen/association-registry/commit/e89d5eba00e7abdea5da9a4e202a79e7ece46656))
* or-3553 merge locaties ([2fd53ed](https://github.com/informatievlaanderen/association-registry/commit/2fd53ed3c3b9bce60aecdae1f7d1c8b2f250edfd))
* or-3554 merge vertegenwoordigers ([5c1f8f6](https://github.com/informatievlaanderen/association-registry/commit/5c1f8f6cf6cdb05b5a92b17cf5c3f109fddfc7be))
* or-3555 merge bankrekeningnummers ([74e57c4](https://github.com/informatievlaanderen/association-registry/commit/74e57c41f5e1aec1cbf2f8da056a0560023d2fc3))
* or-3556 add DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVereniging to ErkenningProjection ([a2224dc](https://github.com/informatievlaanderen/association-registry/commit/a2224dcf74a73e4b58c6a1c09c8c6f3638db679d))
* or-3556 merge erkenningen ([4e3bcfd](https://github.com/informatievlaanderen/association-registry/commit/4e3bcfd290825042e217d4bba1e8196e474f3deb))
* or-3685 add DubbeleVerenigingWerdSamengevoegdMetAuthentiekeVereniging event ([a968318](https://github.com/informatievlaanderen/association-registry/commit/a9683180261c9cc48637512974ca06836d6f920d))
* or-3685 change event and apply in beheer detail ([c16e57e](https://github.com/informatievlaanderen/association-registry/commit/c16e57ecb3d4af47af5241f8b4f7cb241f16ccb2))
* or-3685 dont merge beheerd door kbo properties ([3aa3592](https://github.com/informatievlaanderen/association-registry/commit/3aa3592198829f3be4ceb25a457a4f282273a83f))
* or-3778 merge lidmaatschappen ([3fa7096](https://github.com/informatievlaanderen/association-registry/commit/3fa7096d842efad6d9a3ac713b3a0186d9b85182))
* or-3790 add postman regression generator and skill for features ([ab45b21](https://github.com/informatievlaanderen/association-registry/commit/ab45b216a1eb35f8bb60ae25935f6a95af08b34e))

# [8.345.0](https://github.com/informatievlaanderen/association-registry/compare/v8.344.0...v8.345.0) (2026-10-29)


### Features

* or-3594 implement savetransactional for dubbelbeheer ([2c5a447](https://github.com/informatievlaanderen/association-registry/commit/2c5a447ddbaeeeb5ce550c0f868ec7cf46b5bccb))
* or-3594 read and ingest dubbelbeheer csv from s3 ([1ea5565](https://github.com/informatievlaanderen/association-registry/commit/1ea55656a02ce0c2f736a6a725bd7e10b1bb8325))
* or-3640 allow chaining dubbels ([9711565](https://github.com/informatievlaanderen/association-registry/commit/971156574f162c7647b738a359050c221440a387))
* or-3742 add batch with lease to resume dubbelbeheer import ([5cb191d](https://github.com/informatievlaanderen/association-registry/commit/5cb191dce8fd2aee7bbcd35bfe65f65dfaeeab19))
* or-3742 generate dubbelbeheer rapport ([fbd6767](https://github.com/informatievlaanderen/association-registry/commit/fbd6767dd500508321bb4763887e6c0c2a1dfcc9))
* or-3742 process lines from dubbel import ([8169cde](https://github.com/informatievlaanderen/association-registry/commit/8169cded62f9c94a33bb36b3c0135c587d1aa651))

# [8.344.0](https://github.com/informatievlaanderen/association-registry/compare/v8.343.2...v8.344.0) (2026-10-27)


### Bug Fixes

* enable tcp keep alive for elastic client ([770824b](https://github.com/informatievlaanderen/association-registry/commit/770824b61990bb171bee0804a4a26adc5b0dbf0e))
* or-3620 avoid stale Elasticsearch connections behind ALB idle timeout ([5eb3ffe](https://github.com/informatievlaanderen/association-registry/commit/5eb3ffed5d72baeb77d5000da9bd5b70c0370082))
* or-3620 set RequestTimeoutInSeconds & max MaxRetryTimeoutInSeconds higher ([187f948](https://github.com/informatievlaanderen/association-registry/commit/187f948a96e3d5122135bab185918d8832e618b8))


### Features

* or-3548 add instopzetting to dubbel detectie ([2e118cb](https://github.com/informatievlaanderen/association-registry/commit/2e118cb7872b181da924ccb6c57a456d45f58fd4))

## [8.343.2](https://github.com/informatievlaanderen/association-registry/compare/v8.343.1...v8.343.2) (2026-10-14)

## [8.343.1](https://github.com/informatievlaanderen/association-registry/compare/v8.343.0...v8.343.1) (2026-10-13)


### Bug Fixes

* or-3612 log client correlation id in log context and span attributes ([ea0be07](https://github.com/informatievlaanderen/association-registry/commit/ea0be07bbc347b97146b2c29f2b3162acc923d56))

# [8.343.0](https://github.com/informatievlaanderen/association-registry/compare/v8.342.7...v8.343.0) (2026-10-13)


### Features

* or-3547 include related gemeente postcodes for dubbeldetectie ([db65a2d](https://github.com/informatievlaanderen/association-registry/commit/db65a2d4b3649f2cd28eafe37070c91b6455e847))

## [8.342.7](https://github.com/informatievlaanderen/association-registry/compare/v8.342.6...v8.342.7) (2026-10-13)

## [8.342.6](https://github.com/informatievlaanderen/association-registry/compare/v8.342.5...v8.342.6) (2026-10-08)


### Bug Fixes

* or-3303 allow websites without http or https ([a8f78ef](https://github.com/informatievlaanderen/association-registry/commit/a8f78effcb3946897c9f5eaf4f36ccb41cfdd529))
* or-3540 remove VertegenwoordigersPerVCode projection ([65a1495](https://github.com/informatievlaanderen/association-registry/commit/65a1495e0687881f7f038cffc63ea304dec40ef5))

## [8.342.5](https://github.com/informatievlaanderen/association-registry/compare/v8.342.4...v8.342.5) (2026-10-06)


### Bug Fixes

* or-3445 herbereken geotags for maatschappelijke zetel events ([63fd5c3](https://github.com/informatievlaanderen/association-registry/commit/63fd5c39e9f6c6edf911d2faf37b24c1e06a2890))

## [8.342.4](https://github.com/informatievlaanderen/association-registry/compare/v8.342.3...v8.342.4) (2026-08-27)


### Bug Fixes

* or-3516 add null or whitespace check for validating iban ([24846b3](https://github.com/informatievlaanderen/association-registry/commit/24846b30fb0bbd53cfbb733b23993ff12ab514de))

## [8.342.3](https://github.com/informatievlaanderen/association-registry/compare/v8.342.2...v8.342.3) (2026-08-24)


### Bug Fixes

* or-3469 consider JU and BK kbo status as active in SyncGeefVerenigingService ([88eae2d](https://github.com/informatievlaanderen/association-registry/commit/88eae2d40393756a4977503127abd4841748d435))

## [8.342.2](https://github.com/informatievlaanderen/association-registry/compare/v8.342.1...v8.342.2) (2026-08-24)


### Bug Fixes

* dispose serviceFactory + reduce retry to 1 ([44d3f38](https://github.com/informatievlaanderen/association-registry/commit/44d3f38f42c2160020cdcb0fac7fa80abc7e9f2e))
* memory leaks ([dd57308](https://github.com/informatievlaanderen/association-registry/commit/dd57308eb51a4a356daaa7ceba383c341d004666))
* or-3469 use await for using session ([9ecbbdc](https://github.com/informatievlaanderen/association-registry/commit/9ecbbdced5c2092e1324192c6dc68d1c7a4af4a6))
* sonarcube improvements ([4a08165](https://github.com/informatievlaanderen/association-registry/commit/4a081651aa5150c8ed396fa72b4ed4a7b60ee930))

## [8.342.1](https://github.com/informatievlaanderen/association-registry/compare/v8.342.0...v8.342.1) (2026-08-06)


### Bug Fixes

* or-3406 null validate and throw on empty instopzetting request ([56852f1](https://github.com/informatievlaanderen/association-registry/commit/56852f16235a5b6016b628de8e5c69e4234a5c8f))

# [8.342.0](https://github.com/informatievlaanderen/association-registry/compare/v8.341.0...v8.342.0) (2026-08-06)


### Bug Fixes

* or-3372 set StaleSequenceThreshold to 3s ([838452d](https://github.com/informatievlaanderen/association-registry/commit/838452d7987eccf21fb5418ca61f6c3868aaf33f))


### Features

* or-3333 implement instopzetting in search endpoint ([4486000](https://github.com/informatievlaanderen/association-registry/commit/44860006ee4ca87c98ac83ee2971834ba150b4d7))

# [8.341.0](https://github.com/informatievlaanderen/association-registry/compare/v8.340.0...v8.341.0) (2026-07-29)


### Features

* or-3239 logging for Scheduled Host ([cd4e79f](https://github.com/informatievlaanderen/association-registry/commit/cd4e79f4b9c1cf31b6bae4c5efda5487c4043698))

# [8.340.0](https://github.com/informatievlaanderen/association-registry/compare/v8.339.0...v8.340.0) (2026-07-24)


### Features

* or-3316 run full regression test at 2 AM ([d6ed79d](https://github.com/informatievlaanderen/association-registry/commit/d6ed79db14007d8d9d69acf45f3e5561e6a3e07c))

# [8.339.0](https://github.com/informatievlaanderen/association-registry/compare/v8.338.0...v8.339.0) (2026-07-23)


### Features

* or-3261 fix acm dashboard ([cb6fa00](https://github.com/informatievlaanderen/association-registry/commit/cb6fa00b50a878ce7c2376cd0366e1b2d34728e9))
* or-3261 fix push grafana dashboard ([cc131db](https://github.com/informatievlaanderen/association-registry/commit/cc131db9eca52504345caac515d99d00a4418a07))
* or-3261 use prometheus uid for grafana dashboard ([5fde6c0](https://github.com/informatievlaanderen/association-registry/commit/5fde6c0912ace9f064879fe029731b4af674bf94))

# [8.338.0](https://github.com/informatievlaanderen/association-registry/compare/v8.337.1...v8.338.0) (2026-07-22)


### Bug Fixes

* or-3283 project event VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGemarkeerdAlsDubbel in publiek detail ([0c6c170](https://github.com/informatievlaanderen/association-registry/commit/0c6c170fe5e1acd14f8a685de9d302e412d4dfaf))


### Features

* or-3280 allow in stopzetting in domain ([1cc7801](https://github.com/informatievlaanderen/association-registry/commit/1cc780102b0c5e21300e12b0638daa5baeaaecc9))
* or-3280 fix documentation in stopzetting controller ([1c94eda](https://github.com/informatievlaanderen/association-registry/commit/1c94eda3050eab3052ee16233d07132996627dfb))
* or-3280 implement instopzetting in domain ([6ff77b9](https://github.com/informatievlaanderen/association-registry/commit/6ff77b96eab3c0eb768e9eb1d0c1997bbcbf60df))
* or-3280 implement InStopzettingController ([e99d9cc](https://github.com/informatievlaanderen/association-registry/commit/e99d9ccd15aeada45ad6f25d87905bbbdd0e353b))
* or-3280 implement VerenigingWerdInStopzettingGeplaatst in projections ([39323e3](https://github.com/informatievlaanderen/association-registry/commit/39323e393746275cc860cd342437dcbe39343633))
* or-3280 implement VerenigingWerdUitStopzettingGehaald in projections ([55ba494](https://github.com/informatievlaanderen/association-registry/commit/55ba494ab4c29e95b894cd5c370552f3cc884b01))
* or-3280 implement VerenigingWerdUitStopzettingGehaald in publiek detail & beheer historiek ([aaca079](https://github.com/informatievlaanderen/association-registry/commit/aaca07941ad2e556598e1b1934ea0f80e5400121))
* or-3280 implement zet uit stopzetting in domain ([0d8fdd0](https://github.com/informatievlaanderen/association-registry/commit/0d8fdd00d74c2902223646010908b38bfa1a8c25))
* or-3280 throw right exceptions for in stopzetting status ([7f86810](https://github.com/informatievlaanderen/association-registry/commit/7f8681006d0653e40ac7f7f1bacb1cd148e91d1e))
* or-3283 implement VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGemarkeerdAlsDubbel in projections ([7e35252](https://github.com/informatievlaanderen/association-registry/commit/7e352524ebb84ee3c85cb6324d130852fda55e93))
* or-3283 implement VerenigingWerdUitInStopzettingGehaaldWegensVerenigingWerdGestopt in projections ([f97dde5](https://github.com/informatievlaanderen/association-registry/commit/f97dde53bf01347020fa1af3d3ce5a0a7b69fdad))
* or-3283 set vereniging uit in stopzetting when vereniging werd gemarkeerd als dubbel in domain ([0a5caad](https://github.com/informatievlaanderen/association-registry/commit/0a5caad40875b1daf6f91c33a35d0b8d3bb4d588))
* or-3283 set vereniging uit stopzetting when vereniging werd gestopt in domain ([d46f5ec](https://github.com/informatievlaanderen/association-registry/commit/d46f5ec53bc8f8c687e478bc294a5e8ed59055ad))

## [8.337.1](https://github.com/informatievlaanderen/association-registry/compare/v8.337.0...v8.337.1) (2026-07-16)


### Bug Fixes

* remove outdated dod (force build) ([84047c6](https://github.com/informatievlaanderen/association-registry/commit/84047c6dd95d70fa60ead83aba76674376f1c5df))

# [8.337.0](https://github.com/informatievlaanderen/association-registry/compare/v8.336.0...v8.337.0) (2026-07-16)


### Features

* or-3288 add stream archival with projection cleanup ([d09dcbb](https://github.com/informatievlaanderen/association-registry/commit/d09dcbb5b670ce55fdb827e7de76032105329987))

# [8.336.0](https://github.com/informatievlaanderen/association-registry/compare/v8.335.2...v8.336.0) (2026-07-16)


### Features

* or-3248 introduce 'vereniging werd (niet langer) erkend' events ([393ca7a](https://github.com/informatievlaanderen/association-registry/commit/393ca7a74a675f28c7fa68b9435719585cbdbd13))

## [8.335.2](https://github.com/informatievlaanderen/association-registry/compare/v8.335.1...v8.335.2) (2026-07-10)


### Bug Fixes

* or-3261 use prometheus as uid of datasource for acm dashboard ([14c948c](https://github.com/informatievlaanderen/association-registry/commit/14c948c87f5ac92cabd8a372bf545a36690ee6a8))

## [8.335.1](https://github.com/informatievlaanderen/association-registry/compare/v8.335.0...v8.335.1) (2026-07-10)


### Bug Fixes

* or-3261 use datasource for acm dashboard ([8942a24](https://github.com/informatievlaanderen/association-registry/commit/8942a24d305f25aefd0a7dfa5af9474601391342))

# [8.335.0](https://github.com/informatievlaanderen/association-registry/compare/v8.334.1...v8.335.0) (2026-07-09)


### Bug Fixes

* or-3286 fix unknown bankrekeningnummer id on wijzigen bankrekeningnummer ([072f09c](https://github.com/informatievlaanderen/association-registry/commit/072f09c25bfa3ae5181e92ef3c93afbf592b8e16))
* or-3286 use right message for titularissen moeten uniek zijn ([62f6d1a](https://github.com/informatievlaanderen/association-registry/commit/62f6d1a062f9f97381120ae24a2b763263410ecb))


### Features

* or-3286 allow adding several titularissen on bankrekeningnummers ([d4ab04a](https://github.com/informatievlaanderen/association-registry/commit/d4ab04afc8c2ffbed0ba25ee790e1a68d07fc375))

## [8.334.1](https://github.com/informatievlaanderen/association-registry/compare/v8.334.0...v8.334.1) (2026-07-06)


### Bug Fixes

* or-3270 remove 200 statuscode on valideer bankrekeningnummer ([df2466c](https://github.com/informatievlaanderen/association-registry/commit/df2466c2cba61603a7cb3c394cc9c555691543f2))

# [8.334.0](https://github.com/informatievlaanderen/association-registry/compare/v8.333.0...v8.334.0) (2026-07-03)


### Features

* or-3274 add organisation name to bevestigd door for bankrekeningnummer werd gevalideerd ([4fccac3](https://github.com/informatievlaanderen/association-registry/commit/4fccac3214bdbd4278e35c622d4c9dd279e6f861))

# [8.333.0](https://github.com/informatievlaanderen/association-registry/compare/v8.332.3...v8.333.0) (2026-07-01)


### Bug Fixes

* or-3273 fix incosistent api documentation ([45d54f9](https://github.com/informatievlaanderen/association-registry/commit/45d54f9c19a5b8f723a77db55ae2e8c1a139370c))


### Features

* or-3081 correct KBO status when syncing KBO ([d831bbe](https://github.com/informatievlaanderen/association-registry/commit/d831bbe2d139e886e80e130a3976c5e0c84fdb34))
* or-3081 implement KBOStatusWerdGecorrigeerdNaarActief in projections ([5c248ed](https://github.com/informatievlaanderen/association-registry/commit/5c248edd72836a88194fb86816a51bf56020b49b))
* or-3096 add registration metrics for v1 & v2 ([9cacb44](https://github.com/informatievlaanderen/association-registry/commit/9cacb44c033e54c38448c523fa15f923be6f68ec))

## [8.332.3](https://github.com/informatievlaanderen/association-registry/compare/v8.332.2...v8.332.3) (2026-07-01)


### Bug Fixes

* or-3270 throw exception when bankrekeningnummer validatie is al reeds toegevoegd ([7239521](https://github.com/informatievlaanderen/association-registry/commit/7239521af36908e11ebe2205fa2688940621b8ef))

## [8.332.2](https://github.com/informatievlaanderen/association-registry/compare/v8.332.1...v8.332.2) (2026-06-29)


### Bug Fixes

* or-3261 add ACM API dashboard with environment selector ([58e50eb](https://github.com/informatievlaanderen/association-registry/commit/58e50ebfb8a18d94b75a8eb9638c16ab15404161))

## [8.332.1](https://github.com/informatievlaanderen/association-registry/compare/v8.332.0...v8.332.1) (2026-06-29)


### Bug Fixes

* or-3261 remove example dashboard ([ab78b34](https://github.com/informatievlaanderen/association-registry/commit/ab78b34826ca960613e23c988dd7ef3455d0ea29))

# [8.332.0](https://github.com/informatievlaanderen/association-registry/compare/v8.331.1...v8.332.0) (2026-06-26)


### Features

* or-3261 add first acm response time dashboard ([a92caa4](https://github.com/informatievlaanderen/association-registry/commit/a92caa44f3e6c98731ed2c72738e63579261ab0c))

## [8.331.1](https://github.com/informatievlaanderen/association-registry/compare/v8.331.0...v8.331.1) (2026-06-25)


### Bug Fixes

* or-3125 use geregistreerdDoor for get opvolgers erkenning instead of initiator ([a2895df](https://github.com/informatievlaanderen/association-registry/commit/a2895df5a12297e7a0a515e6b5c4d17626f16fe2))

# [8.331.0](https://github.com/informatievlaanderen/association-registry/compare/v8.330.0...v8.331.0) (2026-06-25)


### Bug Fixes

* or-3254 include inoprichting statussen to determine if onderneming is active ([6be8047](https://github.com/informatievlaanderen/association-registry/commit/6be8047384508e0ca29efcdf36869bede8b6cc3e))


### Features

* or-3062 deploy grafana dasboards via cicd ([45b0286](https://github.com/informatievlaanderen/association-registry/commit/45b0286b907c5915d414e40b8e4594ef4e464540))
* or-3254 add bewaartermijn for VertegenwoordigerWerdVerwijderdUitKbo ([4a315b7](https://github.com/informatievlaanderen/association-registry/commit/4a315b77dab18b2e091986f26184ff91e458a9a5))
* or-3254 create bewaartermijn for added vertegenwoordiger on stopped vereniging and expose context in voeg vertegenwoordigers toe and remove vertegenoordiger ([8893bd1](https://github.com/informatievlaanderen/association-registry/commit/8893bd1efeebdf50c20cef0c59086415cfbff725))
* or-3257 setup local grafana via docker ([2a2e872](https://github.com/informatievlaanderen/association-registry/commit/2a2e872d820e6f4fdb3d64bf01f46e360727bbb1))
* or-3258 create empty grafana dashboard ([b3cdd14](https://github.com/informatievlaanderen/association-registry/commit/b3cdd14f88d9477cf2b8b77802c2669054659b55))
* or-3259 create components in component library dashboard ([b25b77b](https://github.com/informatievlaanderen/association-registry/commit/b25b77beb35430ec3f7f5ec11e08ebd5f4f12002))
* or-3260 setup ci cd to push an example dashboard to grafana ([53590e1](https://github.com/informatievlaanderen/association-registry/commit/53590e16522b0a1c81d36aced48dd524f4f80d43))
* or-3262 add bewaartermijn for VerenigingWerdGestoptInKBO ([5a11579](https://github.com/informatievlaanderen/association-registry/commit/5a11579cae0e4307b7509d009810890a4ad3fc22))

# [8.330.0](https://github.com/informatievlaanderen/association-registry/compare/v8.329.0...v8.330.0) (2026-06-23)


### Features

* or-3125 add erkenning opvolgers ([adc42aa](https://github.com/informatievlaanderen/association-registry/commit/adc42aa8c2678f9c3755ed8024dc798a6b193bc0))
* or-3125 add ErkenningOpvolgersWerdenToegevoegdAlsBeheerder to powerbi historiek ([a2211bb](https://github.com/informatievlaanderen/association-registry/commit/a2211bb0e622f71b292a8d6d2295a1d38b325010))
* or-3125 get opvolger organisaties when GI is niet bevoegd on erkenningen edits ([119c4ad](https://github.com/informatievlaanderen/association-registry/commit/119c4ad0c778632d345736997658b1f7ef95a6c2))
* or-3125 implement get opvolger organisaties from wegwijs client ([49b71b8](https://github.com/informatievlaanderen/association-registry/commit/49b71b85f8c659da2575ea21fc95f397b86b14e7))
* or-3125 implement service to check gemachtigde opvolger organisaties ([3404654](https://github.com/informatievlaanderen/association-registry/commit/340465445efe94c30dbf23cde9845ea8eb048c01))
* or-3125 validate and add gemachtigde organisatie for erkenningen ([5d51f2b](https://github.com/informatievlaanderen/association-registry/commit/5d51f2bfeb5f5cb0616693a707eb42ecbca657a5))

# [8.329.0](https://github.com/informatievlaanderen/association-registry/compare/v8.328.2...v8.329.0) (2026-06-18)


### Features

* create rewrite-command-handler-tests skill ([f89805a](https://github.com/informatievlaanderen/association-registry/commit/f89805a650e803601e7ff7d66ecac114aab669e5))

## [8.328.2](https://github.com/informatievlaanderen/association-registry/compare/v8.328.1...v8.328.2) (2026-06-17)


### Bug Fixes

* or-3074 don't check on null or empty for wijzig erkenning ([82811fa](https://github.com/informatievlaanderen/association-registry/commit/82811faffbfdf89ec40769d15975451a58abe066))

## [8.328.1](https://github.com/informatievlaanderen/association-registry/compare/v8.328.0...v8.328.1) (2026-06-12)


### Bug Fixes

* correct beheer api documentation and request for bankrekeningnummers ([9db290a](https://github.com/informatievlaanderen/association-registry/commit/9db290a9b3221baaab2ac34481747411b487f6fa))
* correct beheer api documentation and request for erkenningen ([8557529](https://github.com/informatievlaanderen/association-registry/commit/8557529d57d40ffa7a282e2d72608bbd66bd1e4e))
* undo removing ProducesJson ([2d9f92b](https://github.com/informatievlaanderen/association-registry/commit/2d9f92ba6639155d3a2aa15711761d37aa262423))

# [8.328.0](https://github.com/informatievlaanderen/association-registry/compare/v8.327.1...v8.328.0) (2026-06-11)


### Features

* or-3086 disable indexing for erkenningen in search ([8730a3c](https://github.com/informatievlaanderen/association-registry/commit/8730a3c7291c828264eab53a994ae55448d215a8))
* or-3086 implement searching on erkende verenigingen ([71e9852](https://github.com/informatievlaanderen/association-registry/commit/71e9852a2d18198edb44028cfb58bc7d1341eec7))

## [8.327.1](https://github.com/informatievlaanderen/association-registry/compare/v8.327.0...v8.327.1) (2026-06-09)


### Bug Fixes

* or-3071 change IpdcProductResponse to also allow parsing instanties ([843bf10](https://github.com/informatievlaanderen/association-registry/commit/843bf10012979b0147e8dd5c62c36df0af0caee4))

# [8.327.0](https://github.com/informatievlaanderen/association-registry/compare/v8.326.1...v8.327.0) (2026-06-09)


### Bug Fixes

* or-3083 allow erkenning lifecycle for dubbele vereniging ([4467dbf](https://github.com/informatievlaanderen/association-registry/commit/4467dbf5028a5e3a6f72892cc76cfe97d47e9027))


### Features

* or-3083 add erkenning werd verlopen in domain ([5cb1670](https://github.com/informatievlaanderen/association-registry/commit/5cb167035c02835203e95ed1d40cbef1b701c17d))
* or-3083 expire erkenningen from scheduled host ([f8065fc](https://github.com/informatievlaanderen/association-registry/commit/f8065fcd6cc6933ed358df495b56be5d242c8675))
* or-3083 project verlopen erkenning events ([131ec90](https://github.com/informatievlaanderen/association-registry/commit/131ec90b9ec527f15731532a9137a82920577260))

## [8.326.1](https://github.com/informatievlaanderen/association-registry/compare/v8.326.0...v8.326.1) (2026-06-09)


### Bug Fixes

* or-3082 activate erkenningen for duplicate verenigingen ([e13dd95](https://github.com/informatievlaanderen/association-registry/commit/e13dd95425b43055dad8f7619026a41082e82356))
* remove erkenningen when vereniging is deleted ([86551b3](https://github.com/informatievlaanderen/association-registry/commit/86551b3c5212c5ff9bf78fa3e1c6edba893c040f))

# [8.326.0](https://github.com/informatievlaanderen/association-registry/compare/v8.325.1...v8.326.0) (2026-06-03)


### Features

* or-3082 activeer erkenning in domain ([39f1fa1](https://github.com/informatievlaanderen/association-registry/commit/39f1fa1096e19e265a32a9edf223ea8eb7c50659))
* or-3082 add erkenningdocument migration and update migrationrunner ([43ed0ab](https://github.com/informatievlaanderen/association-registry/commit/43ed0ab22b97e1ba869a7b04ead1b13bf50ad131))
* or-3082 implement erkenning projection ([ab168b0](https://github.com/informatievlaanderen/association-registry/commit/ab168b06a6feba367861eb78f1e7ab30e4f392e0))
* or-3082 implement erkenning werd geactiveerd in projections ([ce5f81a](https://github.com/informatievlaanderen/association-registry/commit/ce5f81a185e6889699730880c243cb0c4193de80))
* or-3082 query te activeren erkenningen in scheduled host ([2287052](https://github.com/informatievlaanderen/association-registry/commit/2287052c2919e38f52f6ed37fe51397398eb8549))
* or-3082 register activeer erkenning queue ([239cf74](https://github.com/informatievlaanderen/association-registry/commit/239cf74df30926b9b22ebf1c71c6859b17797e04))
* or-3082 use erkenning projection for activeer erkenning on schedueld host ([3232fd9](https://github.com/informatievlaanderen/association-registry/commit/3232fd98ffbf22f5c2de5e9cfa9f81b63a38aeaf))

## [8.325.1](https://github.com/informatievlaanderen/association-registry/compare/v8.325.0...v8.325.1) (2026-06-03)


### Bug Fixes

* or-3204 use product endpoint for ipdc ([b809bf7](https://github.com/informatievlaanderen/association-registry/commit/b809bf7825fc69e7bc032af79110f7fd7b395695))

# [8.325.0](https://github.com/informatievlaanderen/association-registry/compare/v8.324.0...v8.325.0) (2026-06-01)


### Features

* or-3074 allow and save empty hernieuwingsurl in wijzig erkenning ([a32a2f5](https://github.com/informatievlaanderen/association-registry/commit/a32a2f59835f9161778a42657b2fe4c93f6e2734))
* or-3074 implement wijzig erkenning in domain ([dd8329c](https://github.com/informatievlaanderen/association-registry/commit/dd8329c382a263ea6f168fbbba5ef856d40fff69))
* or-3074 implement wijzig erkenning in projecties ([338b8d3](https://github.com/informatievlaanderen/association-registry/commit/338b8d3dd991e6031087aac4f11663e09fa570ce))
* or-3074 remove corrigeer erkenning from api ([98cb9f8](https://github.com/informatievlaanderen/association-registry/commit/98cb9f837c985e70d4e48e73a91bce6912f15ed6))

# [8.324.0](https://github.com/informatievlaanderen/association-registry/compare/v8.323.0...v8.324.0) (2026-05-27)


### Features

* or-3126 errorlogging when sending csv files to S3 bucket in scheduled host ([740f371](https://github.com/informatievlaanderen/association-registry/commit/740f3717ac26b9ed29262b950674859811298e6d))

# [8.323.0](https://github.com/informatievlaanderen/association-registry/compare/v8.322.0...v8.323.0) (2026-05-21)


### Features

* OR-3096 push v1/v2 usage to observ. stack ([59aa5a6](https://github.com/informatievlaanderen/association-registry/commit/59aa5a65c993e77d92ca49fe435245a82ac937cc))

# [8.322.0](https://github.com/informatievlaanderen/association-registry/compare/v8.321.1...v8.322.0) (2026-05-19)


### Bug Fixes

* or-3074 rename CorrigeerErkenningController ([d47ce38](https://github.com/informatievlaanderen/association-registry/commit/d47ce387402f67f4ae411f381c5e217022242e94))
* or-3074 use ValidateAndThrow instead of Validate in erkenning controllers ([4a110a2](https://github.com/informatievlaanderen/association-registry/commit/4a110a2d0f4b718a553deb7eff5133be8ace69ba))


### Features

* or-3074 add validation for empty corrigeererkenning request ([000dd48](https://github.com/informatievlaanderen/association-registry/commit/000dd4814ab3411b6342f1da8f89c391bcfe6c5a))
* or-3074 implement corrigeer erkenning in domain ([dc50281](https://github.com/informatievlaanderen/association-registry/commit/dc50281d201b118c0196ec8b82974e194ade4548))
* or-3074 implement corrigeer erkenning in projections ([79c9d49](https://github.com/informatievlaanderen/association-registry/commit/79c9d494f43191121c55aea72d7f20957e60ee8e))
* or-3074 return erkenningstatus geschorst when huidige status is geschort voor corrigeer erkenning ([7fc3399](https://github.com/informatievlaanderen/association-registry/commit/7fc339906aab6e5508581975a724ab2bf3163834))

## [8.321.1](https://github.com/informatievlaanderen/association-registry/compare/v8.321.0...v8.321.1) (2026-05-13)


### Bug Fixes

* or-3079 use status from event in state for SchorsingVanErkenningWerdOpgeheven ([aaa5a6f](https://github.com/informatievlaanderen/association-registry/commit/aaa5a6fb243da7bb8b7c813a76efc248c7f98bd1))
* or-3101 allow removing erkenning when erkenning is verlopen ([08d8c9b](https://github.com/informatievlaanderen/association-registry/commit/08d8c9bfba81d27f173cfa3903a9b887b5720934))

# [8.321.0](https://github.com/informatievlaanderen/association-registry/compare/v8.320.0...v8.321.0) (2026-05-11)


### Features

* add Gi is niet bevoegd checks on beheer erkenningen ([d376d16](https://github.com/informatievlaanderen/association-registry/commit/d376d164b30544fab16839a70cd20dd7c2c164e0))
* or-3101 implement erkenning werd verwijderd in projections ([9bd89d0](https://github.com/informatievlaanderen/association-registry/commit/9bd89d083a6179a95f825615dc37339862514101))
* or-3101 implement verwijder erkenning in domain ([1a2840d](https://github.com/informatievlaanderen/association-registry/commit/1a2840d3e2e9ff35499b786596621c48be3cd9cf))

# [8.320.0](https://github.com/informatievlaanderen/association-registry/compare/v8.319.0...v8.320.0) (2026-05-08)


### Features

* or-3118 implement corrigeer reden schorsing erkenning in domain ([9258b38](https://github.com/informatievlaanderen/association-registry/commit/9258b38aa93f8689c0395a37efd73dfa521e5b5d))
* or-3118 implement corrigeer reden schorsing erkenning in projections ([609946a](https://github.com/informatievlaanderen/association-registry/commit/609946a52b8c7ad1de608617390eaac360fdd3ef))

# [8.319.0](https://github.com/informatievlaanderen/association-registry/compare/v8.318.1...v8.319.0) (2026-05-08)


### Features

* or-3076 add domain validations for Erkenning werd geschorst ([354dcad](https://github.com/informatievlaanderen/association-registry/commit/354dcad0f7174d38afe35c19afab583d0119343c))
* or-3076 add erkenning werd geschorst in PowerBi projection ([c0e42f7](https://github.com/informatievlaanderen/association-registry/commit/c0e42f743cac6fcde60a1dc358785e8614583a87))
* or-3076 implement ErkenningWerdGeschorst in beheer detail en historiek ([5a850a9](https://github.com/informatievlaanderen/association-registry/commit/5a850a9d2437fbe172dffe2e1242fbf937508c84))
* or-3076 implement ErkenningWerdGeschorst in publiek detail en mutatiedienst ([2f531f4](https://github.com/informatievlaanderen/association-registry/commit/2f531f4665ac0e136c1504e8b8b6353262630aa6))
* or-3076 implement schors erkenning in domain and api ([a705bf9](https://github.com/informatievlaanderen/association-registry/commit/a705bf9f985ae4d84b27ad32e2a2ea187c4f9014))
* or-3076 remove wrapper from SchorsErkenningRequest ([3a838cf](https://github.com/informatievlaanderen/association-registry/commit/3a838cf86a4b947a80c6735f201b0c97a0dea1ca))
* or-3079 implement hef erkenning op in projections ([6b27efc](https://github.com/informatievlaanderen/association-registry/commit/6b27efc9ddda658037af486ebecd25d0190731e4))
* or-3079 implement hef schorsing erkenning op in domain ([c55f5a8](https://github.com/informatievlaanderen/association-registry/commit/c55f5a88510e9cd2ceda923b0ee2acb22689f0a1))

## [8.318.1](https://github.com/informatievlaanderen/association-registry/compare/v8.318.0...v8.318.1) (2026-05-07)


### Bug Fixes

* or-3126 reroute message to command for bewaartermijnen ([3785942](https://github.com/informatievlaanderen/association-registry/commit/3785942f12396bd22ad493309f2eb2b629c80b17))

# [8.318.0](https://github.com/informatievlaanderen/association-registry/compare/v8.317.1...v8.318.0) (2026-05-06)


### Bug Fixes

* or-3126 remove basisregisters api from scheduled host ([6810210](https://github.com/informatievlaanderen/association-registry/commit/6810210b0b286b15bd7682a270ff646e599374e4))
* or-3126 use fixed package for aws for resolving conflict with dynamodb package ([cb16932](https://github.com/informatievlaanderen/association-registry/commit/cb16932fdc21e2e09342260e7f4db6554f13fddc))


### Features

* or-3126 move powerbi exporter to continues scheduled host ([71c14ee](https://github.com/informatievlaanderen/association-registry/commit/71c14ee78b85d25f0200f5597bfe55decaec36c0))

## [8.317.1](https://github.com/informatievlaanderen/association-registry/compare/v8.317.0...v8.317.1) (2026-05-06)


### Bug Fixes

* or-3121 handle eventhandling projection for bewaartermijnen ([026f13f](https://github.com/informatievlaanderen/association-registry/commit/026f13f447499a96cbb3c97430441f8554168d79))
* or-3121 implement rebuild for bewaartermijn event subscription ([3b3c077](https://github.com/informatievlaanderen/association-registry/commit/3b3c0773a464c118e1267ca090b64dca9abf0321))
* or-3121 move eventhandling projection from admin api to admin projections ([910e9c6](https://github.com/informatievlaanderen/association-registry/commit/910e9c6aa63ae5f696dc16df92893db0a2a05183))
* or-3121 notify slack when bewaartermijn message handlers fails ([c76bbd8](https://github.com/informatievlaanderen/association-registry/commit/c76bbd8edfca259a97f46536d1bda5562c2b27c6))

# [8.317.0](https://github.com/informatievlaanderen/association-registry/compare/v8.316.0...v8.317.0) (2026-04-24)


### Features

* or-3071 implement erkenningWerdGeregistreerd in powerbi ([46ae929](https://github.com/informatievlaanderen/association-registry/commit/46ae929aa08e1d5f34fec02b93779b63d235f964))

# [8.316.0](https://github.com/informatievlaanderen/association-registry/compare/v8.315.1...v8.316.0) (2026-04-24)


### Bug Fixes

* or-3071 move slack integrations project under slack folder ([79d342a](https://github.com/informatievlaanderen/association-registry/commit/79d342a158bd5860a0d528c57eee979b56b92eff))
* or-3071 reference right integrations Slack project ([31fae63](https://github.com/informatievlaanderen/association-registry/commit/31fae6359fae4c8a7468a18c16c30a0a06178e70))
* or-3071 reference right integrations Slack project ([a009e88](https://github.com/informatievlaanderen/association-registry/commit/a009e88494398e3355149d7c792e2504697c7b6d))


### Features

* or-3071 add api documentation for detailresponses ([a1afe51](https://github.com/informatievlaanderen/association-registry/commit/a1afe51c54ce860f04bd6676a5ffe55f91d5561c))
* or-3071 add Erkenning status in beheer detail ([5d92e73](https://github.com/informatievlaanderen/association-registry/commit/5d92e73814e545101bb08c04d2602e218e34b924))
* or-3071 add Erkenning to domain ([1bbf17a](https://github.com/informatievlaanderen/association-registry/commit/1bbf17ad74d19a52c883f629f280b9a1b77a2629))
* or-3071 add Erkenningen to beheer detail ([42411a8](https://github.com/informatievlaanderen/association-registry/commit/42411a8d83969cef3fcf5e88e15cff54b2e1f100))
* or-3071 add validations for Erkenning status ([963b2d6](https://github.com/informatievlaanderen/association-registry/commit/963b2d62f5a320f6d016ff68f1f3743545a06ea4))
* or-3071 apply ErkenningWerdGeregistreerd in beheer historiek ([35c5ffa](https://github.com/informatievlaanderen/association-registry/commit/35c5ffabde8a85b4e483cb1577a2e24f553083fb))
* or-3071 ensure ipdc product returns a valid Dutch name ([91c3366](https://github.com/informatievlaanderen/association-registry/commit/91c3366a5db0b541598c7bcf8b8399879510a613))
* or-3071 ensure startdatum erkenning is before einddatum ([c1e1707](https://github.com/informatievlaanderen/association-registry/commit/c1e1707bc2a51cd660eca8d803db2ad6570c33f1))
* or-3071 handle erkenningsPeriode overlapsWith other Periode in Erkenning ([588560a](https://github.com/informatievlaanderen/association-registry/commit/588560a351822970e0920f41da4dcb795306f5de))
* or-3071 implement an ErkenningsPeriode for bepaling erkenningstatus ([262b4fa](https://github.com/informatievlaanderen/association-registry/commit/262b4fab565b512e3fec06129a5500e03c07720a))
* or-3071 implement EnrichGegevensInitiatorMiddleware ([984727b](https://github.com/informatievlaanderen/association-registry/commit/984727ba5e8004e274873eedbd0f3994bd138901))
* or-3071 implement ErkenningWerdGeregistreerd event ([82e59d9](https://github.com/informatievlaanderen/association-registry/commit/82e59d98c4aec6d04e8e7857f74d35199b8acd51))
* or-3071 implement wegwijs integration ([50036d4](https://github.com/informatievlaanderen/association-registry/commit/50036d49c7dcab51dde02b198a0dc3399ee8d039))
* or-3071 make valueobjects of erkenning more strict ([dcd4076](https://github.com/informatievlaanderen/association-registry/commit/dcd4076749f73c202d5543e3d9dc426a99eed111))
* or-3071 map Erkenning status in beheer detail ([3a389e9](https://github.com/informatievlaanderen/association-registry/commit/3a389e9ba9419ac28c8a967233ee70435360b70b))
* or-3071 regenerate resources exceptionmessages ([b6c4f54](https://github.com/informatievlaanderen/association-registry/commit/b6c4f54db944dbfdd801854d0801b5d98875f9bf))
* or-3071 remove erkenning from registratie vereniging requests ([16d4d7f](https://github.com/informatievlaanderen/association-registry/commit/16d4d7f653b862da9e0ae7093867b2c67ea17035))
* or-3071 remove status calculation on projections ([75e2627](https://github.com/informatievlaanderen/association-registry/commit/75e26272b1a832dda7b107816b6dba5f33168b5f))
* or-3071 revert erkenning from registratie VZER and FV ([a0243a1](https://github.com/informatievlaanderen/association-registry/commit/a0243a1c5ca76e64bb3439b314725890b99b565b))
* or-3071 set dateonly to string for detail responses ([c5bf205](https://github.com/informatievlaanderen/association-registry/commit/c5bf2052d5d5c6c8ed93091fe335a5e60db32b73))
* or-3071 set initiator on geregistreerd door ([8b8aa70](https://github.com/informatievlaanderen/association-registry/commit/8b8aa70772f8702540256c44921c9369063beac1))
* or-3071 simplify erkenningstatus ([a7ba94b](https://github.com/informatievlaanderen/association-registry/commit/a7ba94b31a0af4cfa9532763ca5b7fecbbcd4ce2))
* or-3071 status in Erkenningen in PubliekVerenigingDetailProjection ([609db67](https://github.com/informatievlaanderen/association-registry/commit/609db67bd20b9022d85b81d882594d9dfeabdd4e))
* or-3071 throw WebsiteMoetStartenMetHttps for hernieuwingsurl ([6e4ef6d](https://github.com/informatievlaanderen/association-registry/commit/6e4ef6dcd0943b5966ab946b89c8d092d446f626))
* or-3071 use middleware for enriching ipdc product ([fea8ab1](https://github.com/informatievlaanderen/association-registry/commit/fea8ab183d888faaf5c6daacc15f6927208bdb73))

## [8.315.1](https://github.com/informatievlaanderen/association-registry/compare/v8.315.0...v8.315.1) (2026-04-17)


### Bug Fixes

* or-3100 base grate image from arm ([39e19c8](https://github.com/informatievlaanderen/association-registry/commit/39e19c81f2a01e72bef30a67ba96552aa37d7477))
* or-3100 force localstack shell command to stay as one arg. ([b132598](https://github.com/informatievlaanderen/association-registry/commit/b1325987baf209bf764186ad4c7ac577d336a372))
* or-3100 migrate elasticsearch config to env file ([89c9896](https://github.com/informatievlaanderen/association-registry/commit/89c9896b3d5423b8a1474c88247f5d55aca6c5fb))


### Reverts

* Revert "fix: or-3099 create ministack s3 bucket during init" ([75c1cf3](https://github.com/informatievlaanderen/association-registry/commit/75c1cf3eb7232a7c01d749bbda4133e18546f020))

# [8.315.0](https://github.com/informatievlaanderen/association-registry/compare/v8.314.1...v8.315.0) (2026-04-15)


### Bug Fixes

* or-3097 remove WolverineFx.AmazonSqs conflicting with AWSSDK ([79cbfd5](https://github.com/informatievlaanderen/association-registry/commit/79cbfd5366382232b5eee53dd2423dc32a26330d))
* or-3099 create ministack s3 bucket during init ([721b278](https://github.com/informatievlaanderen/association-registry/commit/721b27806c8ad883b4a7b87d9cbfcdd5e41ca38a))


### Features

* or-3097 add enpoints to trigger bewaartermijn scheduled host ([f4e9be3](https://github.com/informatievlaanderen/association-registry/commit/f4e9be3ee3238bf5ffcdf54033cf3e92436a52fa))
* or-3097 make bewaartermijn purgerunner a continues scheduled host ([df3009d](https://github.com/informatievlaanderen/association-registry/commit/df3009d886022635b99c0871a365ea2c24229b65))

## [8.314.1](https://github.com/informatievlaanderen/association-registry/compare/v8.314.0...v8.314.1) (2026-04-14)


### Bug Fixes

* or-3099 introduce ministack instead of localstack ([3ca3bb2](https://github.com/informatievlaanderen/association-registry/commit/3ca3bb284ba1e75e4e88fb4e565715ae49959980))
* or-3099 update github workflow with /bin/sh entrypoint ([1f642e1](https://github.com/informatievlaanderen/association-registry/commit/1f642e12e4dbca2e3bf7c9c8f73bfe7675bcd6ff))
* or-3099 update github workflows to use ministack ([ad501b5](https://github.com/informatievlaanderen/association-registry/commit/ad501b57acae63b2ff323b0abb3ea57b4aaa48f5))

# [8.314.0](https://github.com/informatievlaanderen/association-registry/compare/v8.313.1...v8.314.0) (2026-04-09)


### Features

* or-3095 add bewaartermijn when VerenigingWerdGestopt ([7332ab6](https://github.com/informatievlaanderen/association-registry/commit/7332ab605aa6d399fd807c6749d7d4ba989eff0d))

## [8.313.1](https://github.com/informatievlaanderen/association-registry/compare/v8.313.0...v8.313.1) (2026-04-09)


### Bug Fixes

* or-3061 filter out AdresKonNietOvergenomenWordenUitAdressenregister with specific reason on LocatieZonderAdresMatchProjection projection ([4641152](https://github.com/informatievlaanderen/association-registry/commit/46411522fcff708fa7c061abb43c8393f0d20d47))

# [8.313.0](https://github.com/informatievlaanderen/association-registry/compare/v8.312.0...v8.313.0) (2026-04-08)


### Features

* or-3015 return domain exception for ValidatieBankrekeningnummerIsNietGekend ([20d8ce3](https://github.com/informatievlaanderen/association-registry/commit/20d8ce357ff2042725f3bf00f009ef0a8d583a68))

# [8.312.0](https://github.com/informatievlaanderen/association-registry/compare/v8.311.1...v8.312.0) (2026-04-07)


### Features

* or-3061 catching and notifying in address sync ([d088be9](https://github.com/informatievlaanderen/association-registry/commit/d088be9af130ebdcc18b3b50c39c12b6e01224e1))
* or-3061 sync LocatieZonderAdresMatch with AdressenSync ([b826a80](https://github.com/informatievlaanderen/association-registry/commit/b826a80d2c57494ec0f00f9afcf4d2af891ee962))

## [8.311.1](https://github.com/informatievlaanderen/association-registry/compare/v8.311.0...v8.311.1) (2026-04-02)


### Bug Fixes

* or-3065 apply event VertegenwoordigerPersoonsgegevensWerdenGeanonimiseerd ([b89c448](https://github.com/informatievlaanderen/association-registry/commit/b89c4481569fc6dc308a7c0f622d35eba0d27854))

# [8.311.0](https://github.com/informatievlaanderen/association-registry/compare/v8.310.0...v8.311.0) (2026-04-01)


### Features

* or-3065 implement rebuild for bewaartermijn projection ([fa7144e](https://github.com/informatievlaanderen/association-registry/commit/fa7144e481a36cf89134293fbf0d8578292584d7))

# [8.310.0](https://github.com/informatievlaanderen/association-registry/compare/v8.309.0...v8.310.0) (2026-03-31)


### Bug Fixes

* or-3063 refactor redundant code bewaartermijn ([8c80ab5](https://github.com/informatievlaanderen/association-registry/commit/8c80ab51839b7940063964f71a5c2ab09291b708))
* or-3065 register services on bewaartermijn purgerunner ([1acadc0](https://github.com/informatievlaanderen/association-registry/commit/1acadc0adba476f8d78777c0ddfe61e3bc3a9ddf))


### Features

* or-3063 scheduled task bewaartermijnen ([e8b7206](https://github.com/informatievlaanderen/association-registry/commit/e8b720619388784400184c4fe135098282592855))
* or-3063 use a V2 for BewaartermijnWerdGestart ([93d20db](https://github.com/informatievlaanderen/association-registry/commit/93d20dbcfef89fa15b01188673f50f8a2cf916af))
* or-3065 create Bewaartermijn for VerenigingWerdVerwijderd ([9d5606e](https://github.com/informatievlaanderen/association-registry/commit/9d5606e86fd57b415547084cf6e3b1ceb39ec911))
* or-3065 create Bewaartermijn for VertegenwoordigerWerdVerwijderd ([68c12df](https://github.com/informatievlaanderen/association-registry/commit/68c12df38e358da4b0b2c6104b59e708d2d4027f))
* or-3065 Rebuild event subscription bewaartermijn ([761f1a9](https://github.com/informatievlaanderen/association-registry/commit/761f1a959a701dc6e644f8399fef9b612900cda9))
* or-3065 remove outbox from ksz handler ([e547520](https://github.com/informatievlaanderen/association-registry/commit/e547520b29e2b5bcc7a8f34c5371624564bc820f))
* or-3065 rename project and fix naming ci bewaartermijn purgerunner ([362631e](https://github.com/informatievlaanderen/association-registry/commit/362631eeb1b265f7506352926a29044fb638d20f))
* or-3065 set persoonsgegevens anonymous in upcasters for vertegenwoordigers ([76ae2ad](https://github.com/informatievlaanderen/association-registry/commit/76ae2ad0818ae7b1076164df1e9d816e8dbaec16))
* or-3065 set persoonsgegevens anonymous in upcasters for vertegenwoordigers on FV ([abbc3f4](https://github.com/informatievlaanderen/association-registry/commit/abbc3f4961f3746c477c7a7bb1a9522713c24ada))
* or-3065 set persoonsgegevens anonymous in upcasters for vertegenwoordigers on KBO ([0269c90](https://github.com/informatievlaanderen/association-registry/commit/0269c9006e45b96e98f76b2ca735587234413972))
* or-3065 set persoonsgegevens fields anonymous on beheer historiek ([707f476](https://github.com/informatievlaanderen/association-registry/commit/707f476289e5db72579671c43b96818e2948c6ca))
* or-3065 use an event handler for starting bewaartermijn ([490a5d7](https://github.com/informatievlaanderen/association-registry/commit/490a5d7d8ef71306dffb09656da709994efcccfc))
* or-3065 wolv SubscribeFromSequence on event subscription ([47e68f5](https://github.com/informatievlaanderen/association-registry/commit/47e68f5885e934e14cfbafe2382a567f96a24f4d))
* or-3066 start bewaartermijn for ksz sync overleden persoon ([c85df54](https://github.com/informatievlaanderen/association-registry/commit/c85df54dfa435090f97fbf37599b5c4584391b02))
* or-3068 add VertegenwoordigerPersoonsGegevensWerdenGeanonimiseerd when bewaartermijn verlopen ([98a317f](https://github.com/informatievlaanderen/association-registry/commit/98a317ff2098593344fc629e88a1fee072a59191))
* or-3068 delete VertegenwoordigerPersoonsgegevens and create BewaartermijnWerdVerlopen for VerlopenBewaartermijn ([23a4b2b](https://github.com/informatievlaanderen/association-registry/commit/23a4b2babd9fb482aa84933af67e3fc88171ac7e))
* or-3068 introduce scheduled task for verlopen bewaartermijnen ([28ab45c](https://github.com/informatievlaanderen/association-registry/commit/28ab45cafd6a3b49ea2cd324a87341abe8866ef0))
* or-3068 rename bewaartermijnprocessor to Bewaartermijnen.PurgeRunner ([d75d282](https://github.com/informatievlaanderen/association-registry/commit/d75d2821e520d5d4ec54d9ff9fcf7417fb214331))

# [8.309.0](https://github.com/informatievlaanderen/association-registry/compare/v8.308.6...v8.309.0) (2026-03-19)


### Bug Fixes

* or-3015 refactor after code review ([041af0d](https://github.com/informatievlaanderen/association-registry/commit/041af0d52d7137c967a3f0d8cdc6b53afa202136))


### Features

* or-3015 change way of working valideer bankrek document ([23fcbef](https://github.com/informatievlaanderen/association-registry/commit/23fcbef79de1c6996f6d68852b064586d1d0514a))
* or-3015 implement bankrekeningnummer in PowerBi ([9d2d475](https://github.com/informatievlaanderen/association-registry/commit/9d2d4758cf73fbfcd129f73d7f8cd38ea1163a2b))
* or-3015 implement MaakValidatieBankrekingnummerOngedaan ([301debb](https://github.com/informatievlaanderen/association-registry/commit/301debb45ffd05c89763dc46fd9efa43b12bb681))
* or-3015 implement valideer bankrek document in projections ([bfea5ec](https://github.com/informatievlaanderen/association-registry/commit/bfea5ec4a9683d8c6902337f442bc82baf43f550))
* or-3015 log if event BankrekeningnummerWerdGevalideerdZonderPersoonsgegevens exists ([0a2770b](https://github.com/informatievlaanderen/association-registry/commit/0a2770bb1085ec47e5d94a3d4b237d325e5fe979))
* or-3015 maakvalidatiebankrekeningnummerongedaan in projections ([e980a6c](https://github.com/informatievlaanderen/association-registry/commit/e980a6cb08a158d4cb9857bf440ce00c360a5e69))
* or-3015 refactor validatie bankrekeningnummer ongedaan ([5db0e54](https://github.com/informatievlaanderen/association-registry/commit/5db0e54ebb658a7a4e0830bf747275862220d9a0))

## [8.308.6](https://github.com/informatievlaanderen/association-registry/compare/v8.308.5...v8.308.6) (2026-03-12)


### Bug Fixes

* or-3067 dont use coordinator so rebuilds are parallel on acm and public ([117774d](https://github.com/informatievlaanderen/association-registry/commit/117774d1dd227e443f3da08a191f9499a1c37b25))

## [8.308.5](https://github.com/informatievlaanderen/association-registry/compare/v8.308.4...v8.308.5) (2026-03-12)


### Bug Fixes

* or-3067 dont use coordinator so rebuilds are parallel on admin ([2ccb532](https://github.com/informatievlaanderen/association-registry/commit/2ccb53275ac39e5ce8cd3a9e1ed80cadcfb86528))

## [8.308.4](https://github.com/informatievlaanderen/association-registry/compare/v8.308.3...v8.308.4) (2026-03-12)


### Bug Fixes

* or-3067 remove UseOptimizedProjectionRebuilds ([baeb117](https://github.com/informatievlaanderen/association-registry/commit/baeb117bdfd8115db0593388416a8a07fa8f4b4a))
* or-3067 use coordinator for deamon rebuilds ([b8eed68](https://github.com/informatievlaanderen/association-registry/commit/b8eed68ec847084c8ffcb604fdb041f8d679660b))

## [8.308.3](https://github.com/informatievlaanderen/association-registry/compare/v8.308.2...v8.308.3) (2026-03-11)


### Bug Fixes

* or-3067 stop agents before and start agents after rebuilding ([7dbe40d](https://github.com/informatievlaanderen/association-registry/commit/7dbe40d55add37f29137b9c5736933d2455edd9c))

## [8.308.2](https://github.com/informatievlaanderen/association-registry/compare/v8.308.1...v8.308.2) (2026-03-11)


### Bug Fixes

* or-3067 set public projections rebuild same as admin ([ae3ef2b](https://github.com/informatievlaanderen/association-registry/commit/ae3ef2bfeeb0aca8cf5000e736aff064185c9217))

## [8.308.1](https://github.com/informatievlaanderen/association-registry/compare/v8.308.0...v8.308.1) (2026-03-11)


### Bug Fixes

* or-3067 register event types and bankrekeningnummerpersoonsgegevens doc on acm api ([98f96e2](https://github.com/informatievlaanderen/association-registry/commit/98f96e29403ca2c9785aa1ddea76d5d0395186fc))

# [8.308.0](https://github.com/informatievlaanderen/association-registry/compare/v8.307.2...v8.308.0) (2026-03-09)


### Features

* or-3039 add enpoint to sync several verenigingen with ksz ([45712da](https://github.com/informatievlaanderen/association-registry/commit/45712da3a037f72723737c2586a64f14aec1a19d))

## [8.307.2](https://github.com/informatievlaanderen/association-registry/compare/v8.307.1...v8.307.2) (2026-03-09)


### Bug Fixes

* cleanup usings to trigger release ([93605f9](https://github.com/informatievlaanderen/association-registry/commit/93605f92a361e57aaef38aaf880103f2625789a0))

## [8.307.1](https://github.com/informatievlaanderen/association-registry/compare/v8.307.0...v8.307.1) (2026-03-06)


### Bug Fixes

* or-3039 call right endpoint for rebuild powerbi dubbeldetectie ([278cf96](https://github.com/informatievlaanderen/association-registry/commit/278cf96d0416335bf8562f620991305410fc79f6))

# [8.307.0](https://github.com/informatievlaanderen/association-registry/compare/v8.306.1...v8.307.0) (2026-03-06)


### Features

* or-3039 add custom naming to beheer projections ([c394042](https://github.com/informatievlaanderen/association-registry/commit/c394042e289503d6d55c90c79797d5a3f699fcd6))

## [8.306.1](https://github.com/informatievlaanderen/association-registry/compare/v8.306.0...v8.306.1) (2026-03-03)


### Bug Fixes

* or-3039 change projection name of kbo sync historiek ([c868988](https://github.com/informatievlaanderen/association-registry/commit/c868988d6ea45139cc8577c5e115226bb02fc3e2))

# [8.306.0](https://github.com/informatievlaanderen/association-registry/compare/v8.305.2...v8.306.0) (2026-03-02)


### Bug Fixes

* or-3039 make sequence id long ([69eac22](https://github.com/informatievlaanderen/association-registry/commit/69eac222aa684b5c5df7b231731233f2ecc7f394))
* or-3039 remove KszSyncHeeftVertegenwoordigerBevestigd from beheer historiek projection ([a34ec42](https://github.com/informatievlaanderen/association-registry/commit/a34ec422015b9d8b0690c5f2fc25e6dda11e326f))


### Features

* or-3039 add BeheerKszSyncHistoriekProjection ([b8d2b0c](https://github.com/informatievlaanderen/association-registry/commit/b8d2b0c0c62e2ed3d28d7e78b16d0bf3bda13503))
* or-3039 add ksz historiek controller ([3156181](https://github.com/informatievlaanderen/association-registry/commit/315618182820f6c1897604b5beceb3b043266aaa))
* or-3039 add migration for BeheerKszSyncHistoriekProjection ([49b839e](https://github.com/informatievlaanderen/association-registry/commit/49b839eedbd768013151c0ebb035be4ece47f324))
* or-3039 implement KszSyncHistoriekQuery ([c4f13a1](https://github.com/informatievlaanderen/association-registry/commit/c4f13a1f4c552d7f36cf8962d26d2a35c11c654c))
* or-3039 rebuild BeheerKszSyncHistoriekProjection and VertegenwoordigersPerVCodeDocument ([fdd00fa](https://github.com/informatievlaanderen/association-registry/commit/fdd00fa0de07ee25390066dbe9c1cacf1ad82205))

## [8.305.2](https://github.com/informatievlaanderen/association-registry/compare/v8.305.1...v8.305.2) (2026-03-02)


### Bug Fixes

* or-2997 log length hoofdactiviteiten for fv werd geregistreerd ([a6f076c](https://github.com/informatievlaanderen/association-registry/commit/a6f076c9a13e08a53650998de801db0374f2c568))
* or-2997 map bankrekeningnummers in beheer historiek for vzer ([1548c37](https://github.com/informatievlaanderen/association-registry/commit/1548c37708654313a880ef69244e51ad572a9155))

## [8.305.1](https://github.com/informatievlaanderen/association-registry/compare/v8.305.0...v8.305.1) (2026-02-26)


### Bug Fixes

* or-3039 fix VzerOrFvExistsQuery ([7a0c603](https://github.com/informatievlaanderen/association-registry/commit/7a0c6030b523698aeffe3fff39b6f76172454e13))

# [8.305.0](https://github.com/informatievlaanderen/association-registry/compare/v8.304.2...v8.305.0) (2026-02-24)


### Features

* or-3039 add GlobalKszPivotPointQuery for ksz vertegenwoordiger projection ([0fb5739](https://github.com/informatievlaanderen/association-registry/commit/0fb5739bfaf92fdc08b9b00d8a61ea111801ee2d))
* or-3039 add initial ksz sync controller ([fc9159b](https://github.com/informatievlaanderen/association-registry/commit/fc9159b20a186ca343feccdeba2222e1f8fdd955))
* or-3039 introduce a query to check if vcode exists ([7757f5e](https://github.com/informatievlaanderen/association-registry/commit/7757f5eee64bb514e879580b7798b3b216fe82e1))

## [8.304.2](https://github.com/informatievlaanderen/association-registry/compare/v8.304.1...v8.304.2) (2026-02-19)


### Bug Fixes

* or-3035 make use of an early logger, and no more context.logger except for initialisation ([779b9ae](https://github.com/informatievlaanderen/association-registry/commit/779b9ae341c19162504b4d3f8eff3c1f8641f873))

## [8.304.1](https://github.com/informatievlaanderen/association-registry/compare/v8.304.0...v8.304.1) (2026-02-19)


### Bug Fixes

* or-3035 make use of correct logger ([67c86f0](https://github.com/informatievlaanderen/association-registry/commit/67c86f063830e0adb500df82db540112e700334a))

# [8.304.0](https://github.com/informatievlaanderen/association-registry/compare/v8.303.1...v8.304.0) (2026-02-18)


### Bug Fixes

* or-3035 distinct by vcode and vertegenwoordiger for syncing overleden ksz persoon ([1b365c5](https://github.com/informatievlaanderen/association-registry/commit/1b365c5e15daf2106d6558690f04ddfa8f07b67b))


### Features

* or-3035 add retry policy on handling kbo ksz sync ([70c0da7](https://github.com/informatievlaanderen/association-registry/commit/70c0da75dbaaac7593b83876472c6bfc44be5580))
* or-3035 throw specific exceptions on kbo ksz sync for more information ([d772fd6](https://github.com/informatievlaanderen/association-registry/commit/d772fd69c96b50030d22a50af0aae705cf190148))

## [8.303.1](https://github.com/informatievlaanderen/association-registry/compare/v8.303.0...v8.303.1) (2026-02-17)


### Bug Fixes

* or-3032 only sync functies with persoon ([7448159](https://github.com/informatievlaanderen/association-registry/commit/74481596630192987f59e36749cbda929d52dc53))

# [8.303.0](https://github.com/informatievlaanderen/association-registry/compare/v8.302.0...v8.303.0) (2026-02-17)


### Features

* or-2977 add bankreknr to registratie vzer ([6afea2d](https://github.com/informatievlaanderen/association-registry/commit/6afea2def929a9fdbd5faa4009b7826b45aabd4b))
* or-3023 allow removing gi bankreknr on kbo verenigingen ([d8a3af2](https://github.com/informatievlaanderen/association-registry/commit/d8a3af27c7458541911ce172c20fa0afc5396a38))

# [8.302.0](https://github.com/informatievlaanderen/association-registry/compare/v8.301.0...v8.302.0) (2026-02-10)


### Features

* or-3022 add bankreknr to a kbo vereniging ([e31aa3c](https://github.com/informatievlaanderen/association-registry/commit/e31aa3c3d22a448fe528666d4db3a5153125b528))

# [8.301.0](https://github.com/informatievlaanderen/association-registry/compare/v8.300.1...v8.301.0) (2026-02-10)


### Features

* or-3021 make kbo owner of bankreknr on kbo sync ([710c3f5](https://github.com/informatievlaanderen/association-registry/commit/710c3f51d3106114b4bf7e83521fcdc79dea4a3b))

## [8.300.1](https://github.com/informatievlaanderen/association-registry/compare/v8.300.0...v8.300.1) (2026-02-05)


### Bug Fixes

* or-3027 fix swagger doc of controller ([691b812](https://github.com/informatievlaanderen/association-registry/commit/691b812dd98966a93d3886384e80fbe310de4824))

# [8.300.0](https://github.com/informatievlaanderen/association-registry/compare/v8.299.0...v8.300.0) (2026-02-04)


### Features

* or-3019 wijziging titularis maakt validatie bankrek ongedaan ([5d7cb93](https://github.com/informatievlaanderen/association-registry/commit/5d7cb93f62e3c42d5fe242670abee87ff0fca3f3))

# [8.299.0](https://github.com/informatievlaanderen/association-registry/compare/v8.298.3...v8.299.0) (2026-02-03)


### Bug Fixes

* or-3028 hide internal wolverine api documentation ([a067d29](https://github.com/informatievlaanderen/association-registry/commit/a067d29e639f3743429ed786672c1427db3ea04e))


### Features

* or-2998 save iban with spaces ([2840e32](https://github.com/informatievlaanderen/association-registry/commit/2840e328662630d176286a6187c542889398f497))

## [8.298.3](https://github.com/informatievlaanderen/association-registry/compare/v8.298.2...v8.298.3) (2026-02-02)


### Bug Fixes

* or-3017 force integers in api urls ([60825d3](https://github.com/informatievlaanderen/association-registry/commit/60825d3d0f4e26bc3a46d43f30a60dcc1adc9849))
* or-3018 introduce selective logging of commands ([19bf3ff](https://github.com/informatievlaanderen/association-registry/commit/19bf3ff31d90efc8cdbdd8f9c92a0b60badd27bc))

## [8.298.2](https://github.com/informatievlaanderen/association-registry/compare/v8.298.1...v8.298.2) (2026-01-30)


### Bug Fixes

* or-3003 fix query for filtering include kbo verenigingen acm api ([d115df3](https://github.com/informatievlaanderen/association-registry/commit/d115df33c52801d89bd916956909fb21aa2e3044))

## [8.298.1](https://github.com/informatievlaanderen/association-registry/compare/v8.298.0...v8.298.1) (2026-01-29)


### Bug Fixes

* or-2994 fix validation for wijzig bankrekeningnummers ([51d9851](https://github.com/informatievlaanderen/association-registry/commit/51d98513133956d3dde483fa7d5909835114c242))

# [8.298.0](https://github.com/informatievlaanderen/association-registry/compare/v8.297.0...v8.298.0) (2026-01-29)


### Features

* or-2995 valideer bankrekeningnummers ([bcfce76](https://github.com/informatievlaanderen/association-registry/commit/bcfce76341d07fa0d8f2f9432c510764874e45e7))

# [8.297.0](https://github.com/informatievlaanderen/association-registry/compare/v8.296.0...v8.297.0) (2026-01-29)


### Features

* or-2996 introduce new interfaces ([890e950](https://github.com/informatievlaanderen/association-registry/commit/890e950ebe405499b329922d142bd10ea426df00))
* or-2996 move queries from repo to queryService ([ab593f8](https://github.com/informatievlaanderen/association-registry/commit/ab593f8490cfe454bea02eb6b311d9f840300c49))

# [8.296.0](https://github.com/informatievlaanderen/association-registry/compare/v8.295.2...v8.296.0) (2026-01-27)


### Features

* or-2994 wijzig bankrekeningnummers ([ba10a1b](https://github.com/informatievlaanderen/association-registry/commit/ba10a1bef54dff356800b85569e19cc5f35e80ea))

## [8.295.2](https://github.com/informatievlaanderen/association-registry/compare/v8.295.1...v8.295.2) (2026-01-23)


### Bug Fixes

* or-2980 fix exception message ([d390ba8](https://github.com/informatievlaanderen/association-registry/commit/d390ba8db9cd5d9106622ac3c9babf2852e36185))
* or-2980 remove bankrekeningnr throw exception when banrekeningnr unknown ([d33045a](https://github.com/informatievlaanderen/association-registry/commit/d33045af3ea6eb434f2a4d1f03126cf7d52c9c18))

## [8.295.1](https://github.com/informatievlaanderen/association-registry/compare/v8.295.0...v8.295.1) (2026-01-22)


### Bug Fixes

* or-2978 fix test kbo bankrekeningnummer ([0096378](https://github.com/informatievlaanderen/association-registry/commit/0096378c5c1d8eef99e540847602a0758ba236bf))
* or-2978 map bankrekeningnummerId in beheer detail ([1b324e2](https://github.com/informatievlaanderen/association-registry/commit/1b324e2dfbd338dbfb3eacc4cfee8f7b62037251))

# [8.295.0](https://github.com/informatievlaanderen/association-registry/compare/v8.294.1...v8.295.0) (2026-01-22)


### Features

* or-2980 remove bankrekeningnummers ([d20a86e](https://github.com/informatievlaanderen/association-registry/commit/d20a86e80ccf0f6ca5589a08a05f04c0d849ac4f))

## [8.294.1](https://github.com/informatievlaanderen/association-registry/compare/v8.294.0...v8.294.1) (2026-01-22)


### Bug Fixes

* or-2978 pass titularis value ([1097a83](https://github.com/informatievlaanderen/association-registry/commit/1097a836a825810bd186d71211d2b9d755d72fb8))

# [8.294.0](https://github.com/informatievlaanderen/association-registry/compare/v8.293.4...v8.294.0) (2026-01-21)


### Features

* or-2999 split persoonsgegevens from BankrekeningnummerWerdToegevoegd ([a3ba787](https://github.com/informatievlaanderen/association-registry/commit/a3ba787eccbcfdaedcddc53183ecfc32af7b4cad))

## [8.293.4](https://github.com/informatievlaanderen/association-registry/compare/v8.293.3...v8.293.4) (2026-01-21)


### Bug Fixes

* or-2978 only add amount of bankrekeningen for powerbi instead of details ([4c21148](https://github.com/informatievlaanderen/association-registry/commit/4c2114820515254d5d3fc835d2a5490dc554f5c1))

## [8.293.3](https://github.com/informatievlaanderen/association-registry/compare/v8.293.2...v8.293.3) (2026-01-19)


### Bug Fixes

* or-2993 set up pre-commit hooks, document code_quality_setup ([1c04927](https://github.com/informatievlaanderen/association-registry/commit/1c04927713e4ecb26ba0472efd91551e90a2fb07))

## [8.293.2](https://github.com/informatievlaanderen/association-registry/compare/v8.293.1...v8.293.2) (2026-01-15)


### Bug Fixes

* or-2993 register postalnutslauinfo document ([dec6a06](https://github.com/informatievlaanderen/association-registry/commit/dec6a0626614ca7e0b28621cb700de55cc499b93))

## [8.293.1](https://github.com/informatievlaanderen/association-registry/compare/v8.293.0...v8.293.1) (2026-01-15)


### Bug Fixes

* or-2993 register verenigingstate document ([5ae66b1](https://github.com/informatievlaanderen/association-registry/commit/5ae66b1da4d44b1e0869400cc8b36ec730b7d668))

# [8.293.0](https://github.com/informatievlaanderen/association-registry/compare/v8.292.0...v8.293.0) (2026-01-15)


### Bug Fixes

* or-2993 typo ([0c5de3b](https://github.com/informatievlaanderen/association-registry/commit/0c5de3b4c81044390564daa211de47c6fc7a46a7))


### Features

* or-2993 increase timeout for test ([253373b](https://github.com/informatievlaanderen/association-registry/commit/253373bce9214464103a8ef3d7672be4b78b3419))
* or-2993 register VertegenwoordigerPersoonsgegevensDocument in address sync ([bd83363](https://github.com/informatievlaanderen/association-registry/commit/bd833637a83380c6325633fffb2d2c095a210ee1))

# [8.292.0](https://github.com/informatievlaanderen/association-registry/compare/v8.291.0...v8.292.0) (2026-01-15)


### Bug Fixes

* or-2984 set flags for bankrekening request body ([f337342](https://github.com/informatievlaanderen/association-registry/commit/f337342ef80951cf751b6d920a7dc0fba90eebc3))


### Features

* or-2993 register all event types ([3ecc699](https://github.com/informatievlaanderen/association-registry/commit/3ecc699261652014115a98b7eb6ae61d9d9b17a0))

# [8.291.0](https://github.com/informatievlaanderen/association-registry/compare/v8.290.1...v8.291.0) (2026-01-15)


### Bug Fixes

* or-2978 map bankrekeningnummers from magda vereniging ([fd239ae](https://github.com/informatievlaanderen/association-registry/commit/fd239aec16e47f65b0912cf652527ce8dd725a8a))


### Features

* or-2993 move address sync build to docker ([a534133](https://github.com/informatievlaanderen/association-registry/commit/a5341331ec29c002d2ddc729ce3eb52ea905ea8c))

## [8.290.1](https://github.com/informatievlaanderen/association-registry/compare/v8.290.0...v8.290.1) (2026-01-15)


### Bug Fixes

* or-2992 save persoonsgegevens after EventStreamUnexpectedMaxEventIdException ([826fac8](https://github.com/informatievlaanderen/association-registry/commit/826fac8bf2e170cf0d1f1765f43c6b5fdb92ab3b))

# [8.290.0](https://github.com/informatievlaanderen/association-registry/compare/v8.289.1...v8.290.0) (2026-01-15)


### Features

* or-2993 fix code generation for address sync to reduce mem pressure ([bd2daf6](https://github.com/informatievlaanderen/association-registry/commit/bd2daf6de0b43c057b6625f03ff86b7f85b0248a))

## [8.289.1](https://github.com/informatievlaanderen/association-registry/compare/v8.289.0...v8.289.1) (2026-01-14)


### Bug Fixes

* or-2978 fix validation for bankrekeningnr request ([da08f58](https://github.com/informatievlaanderen/association-registry/commit/da08f58ef12375cca16ee9ab5516f30f9cc3214f))
* or-2978 set doel to string empty when null on request ([ffaf31b](https://github.com/informatievlaanderen/association-registry/commit/ffaf31b49deff52cdda1ff8755b77a7da66cb323))

# [8.289.0](https://github.com/informatievlaanderen/association-registry/compare/v8.288.0...v8.289.0) (2026-01-14)


### Bug Fixes

* or-2984 change validations for bankrekeningen ([6bd993b](https://github.com/informatievlaanderen/association-registry/commit/6bd993b5a396ad69f634eb6cd2dc55957dc4a201))


### Features

* or-2984 sync bankrekeningen met kbo ([1e321e3](https://github.com/informatievlaanderen/association-registry/commit/1e321e3aca05c5bd432ea58e00bfc3244523bd76))

# [8.288.0](https://github.com/informatievlaanderen/association-registry/compare/v8.287.10...v8.288.0) (2026-01-13)


### Bug Fixes

* or-2978 make sure validation error messages properties have the correct casing ([58dabb8](https://github.com/informatievlaanderen/association-registry/commit/58dabb86a3dd962189b37a33ea14d7a8c66db7a7))


### Features

* or-2978 add domain validation for iban ([bd56c89](https://github.com/informatievlaanderen/association-registry/commit/bd56c89c42c93d8a1a0c5133d2cbd7fcf01a4412))
* or-2978 add request validations for voeg bankrekening toe ([c2f0200](https://github.com/informatievlaanderen/association-registry/commit/c2f0200e752d1c9c49d5f0ad682442f931bb4274))
* or-2978 finish flow voeg bankrekeningnummer toe ([6a83706](https://github.com/informatievlaanderen/association-registry/commit/6a8370656c6cab2145ee434e8eaec5581c8e88a9))
* or-2978 implement bankrekeningwerdtoegevoegd in projections ([83c5e7b](https://github.com/informatievlaanderen/association-registry/commit/83c5e7b4e7d305d85dc9448b2fb4a4f2eebe9edd))
* or-2978 implement voeg bankrekening toe in domain ([707e481](https://github.com/informatievlaanderen/association-registry/commit/707e481c0899b595cc436009e2e472ea20456bbe))
* or-2979 implement bankrekeningnummers in beheer detail ([d4c0190](https://github.com/informatievlaanderen/association-registry/commit/d4c01907ece80ad8b2f7c55662a7f7787e68960a))

## [8.287.10](https://github.com/informatievlaanderen/association-registry/compare/v8.287.9...v8.287.10) (2026-01-12)


### Bug Fixes

* or-2991 set camel casing sync messages ([3a425e8](https://github.com/informatievlaanderen/association-registry/commit/3a425e8a3fb715b36964896180a50a764f37cd10))

## [8.287.9](https://github.com/informatievlaanderen/association-registry/compare/v8.287.8...v8.287.9) (2026-01-12)


### Bug Fixes

* or-2942 disable durable outbox so wolverine does not batch too much entries in 1 request ([1520d58](https://github.com/informatievlaanderen/association-registry/commit/1520d5813b43a98bcceb73ced5b3db73c577417c))

## [8.287.8](https://github.com/informatievlaanderen/association-registry/compare/v8.287.7...v8.287.8) (2026-01-12)


### Bug Fixes

* or-2942 dont wrap sync kbo message in cloud event ([069c348](https://github.com/informatievlaanderen/association-registry/commit/069c3482a672be6643559d739305e2c395e221ad))

## [8.287.7](https://github.com/informatievlaanderen/association-registry/compare/v8.287.6...v8.287.7) (2026-01-12)


### Bug Fixes

* or-2942 send to sqs inline ([5341413](https://github.com/informatievlaanderen/association-registry/commit/53414131a5f45e7b50b3a6ff20eae5dff4671a3f))

## [8.287.6](https://github.com/informatievlaanderen/association-registry/compare/v8.287.5...v8.287.6) (2026-01-09)


### Bug Fixes

* or-2942 reuse cloud events way of working from lambdas ([d7b0e0a](https://github.com/informatievlaanderen/association-registry/commit/d7b0e0a009a21d2e1bf725eb771a7a1f4f6d2892))

## [8.287.5](https://github.com/informatievlaanderen/association-registry/compare/v8.287.4...v8.287.5) (2026-01-09)


### Bug Fixes

* or-2942 use cloud events for kbo sync message ([0a8faba](https://github.com/informatievlaanderen/association-registry/commit/0a8faba6a311364c53a131fdaffb5da8e29a25e0))

## [8.287.4](https://github.com/informatievlaanderen/association-registry/compare/v8.287.3...v8.287.4) (2026-01-09)


### Bug Fixes

* or-2942 use cloud events for kbo sync ([59ce967](https://github.com/informatievlaanderen/association-registry/commit/59ce9672734b0b557539da0bc893a2f0b8f3a6bf))

## [8.287.3](https://github.com/informatievlaanderen/association-registry/compare/v8.287.2...v8.287.3) (2026-01-09)


### Bug Fixes

* or-2942 upgrade wolv/marten ([095e5d2](https://github.com/informatievlaanderen/association-registry/commit/095e5d2faafa7ff2a278e67223411f6a60758ddd))

## [8.287.2](https://github.com/informatievlaanderen/association-registry/compare/v8.287.1...v8.287.2) (2026-01-09)


### Bug Fixes

* or-2942 use durable in/outbox ([1407585](https://github.com/informatievlaanderen/association-registry/commit/14075851cce4f0598b1955cd1f328aead9ca1d00))

## [8.287.1](https://github.com/informatievlaanderen/association-registry/compare/v8.287.0...v8.287.1) (2026-01-09)


### Bug Fixes

* or-2942 include TeSynchroniserenKboNummerMessage in wolverine discovery ([a47ad30](https://github.com/informatievlaanderen/association-registry/commit/a47ad307c4386bcffa482195bafaa12c1a9062ec))

# [8.287.0](https://github.com/informatievlaanderen/association-registry/compare/v8.286.0...v8.287.0) (2026-01-09)


### Features

* or-2942 decrease parallellism for kbo sync ([0e8cbdf](https://github.com/informatievlaanderen/association-registry/commit/0e8cbdfec6d55d749f7a1c5cecc623feaa6b4723))

# [8.286.0](https://github.com/informatievlaanderen/association-registry/compare/v8.285.5...v8.286.0) (2026-01-09)


### Features

* or-2942 catch any exception while trying to parse cloudwatch ([e58c95e](https://github.com/informatievlaanderen/association-registry/commit/e58c95e9a50b00662a02588365d8effe4774f62c))

## [8.285.5](https://github.com/informatievlaanderen/association-registry/compare/v8.285.4...v8.285.5) (2026-01-08)


### Bug Fixes

* or-2989 set wolv TypeLoadMode to auto ([ee3fb10](https://github.com/informatievlaanderen/association-registry/commit/ee3fb107376e5674c6218e9a25a0634dfd693bc2))

## [8.285.4](https://github.com/informatievlaanderen/association-registry/compare/v8.285.3...v8.285.4) (2026-01-07)


### Bug Fixes

* or-2989 fix invald appsettings file ([3efa9b4](https://github.com/informatievlaanderen/association-registry/commit/3efa9b41e7b92db633b6cd58f0427efc571807d3))
* or-2989 move postgressql to correct place ([ee7ba2e](https://github.com/informatievlaanderen/association-registry/commit/ee7ba2eea2b6180f3a6fb83f485d723c968eac8e))
* or-2989 reduce memory usage by pregen adres sync ([af82627](https://github.com/informatievlaanderen/association-registry/commit/af82627ba6c19394ef357587db805904dba36973))
* or-2989 set addresssync options ([0f11f17](https://github.com/informatievlaanderen/association-registry/commit/0f11f17dbe6a8676cd6f362136797b240264c274))
* or-2989 set default postgres appsetting in addresssync ([745b1d2](https://github.com/informatievlaanderen/association-registry/commit/745b1d28ba364c5f3c8e11b8368d302014d50fbf))

## [8.285.3](https://github.com/informatievlaanderen/association-registry/compare/v8.285.2...v8.285.3) (2025-12-29)

## [8.285.2](https://github.com/informatievlaanderen/association-registry/compare/v8.285.1...v8.285.2) (2025-12-27)


### Bug Fixes

* or-2942 fix lambda invocation and cold start detector metrics ([16bf980](https://github.com/informatievlaanderen/association-registry/commit/16bf980bc02bb23bd672ee82152e563394dc8ca8))
* or-2942 use delta temporality ([146f856](https://github.com/informatievlaanderen/association-registry/commit/146f8564b3edc581e9e78c69345dcb7adc5bedb7))

## [8.285.1](https://github.com/informatievlaanderen/association-registry/compare/v8.285.0...v8.285.1) (2025-12-24)


### Bug Fixes

* or-2942 don't push first response events ([c7e093f](https://github.com/informatievlaanderen/association-registry/commit/c7e093fbfc597dd896436966488d7ef6e35f268b))

# [8.285.0](https://github.com/informatievlaanderen/association-registry/compare/v8.284.9...v8.285.0) (2025-12-24)


### Bug Fixes

* or-2942 make sure logs get sent to grafana when throwing ([d3a8116](https://github.com/informatievlaanderen/association-registry/commit/d3a8116193ef4ed70b27c375a74b8eeda8058076))


### Features

* or-2942 introduce cloud events in kbo sync messaging ([9c239e7](https://github.com/informatievlaanderen/association-registry/commit/9c239e7b82c526769da04e6fbe7144496251d230))

## [8.284.9](https://github.com/informatievlaanderen/association-registry/compare/v8.284.8...v8.284.9) (2025-12-23)


### Bug Fixes

* or-2942 move kbo sync handler to kbo sync project ([66e8e2f](https://github.com/informatievlaanderen/association-registry/commit/66e8e2fc339b0076814c70b207e3adcbab0999f9))

## [8.284.8](https://github.com/informatievlaanderen/association-registry/compare/v8.284.7...v8.284.8) (2025-12-23)


### Bug Fixes

* or-2942 set flush time to totalmilliseconds ([3212f7d](https://github.com/informatievlaanderen/association-registry/commit/3212f7d57d05f205cd028b89c205e30597a142eb))
* or-2985 register upcast events in adres sync ([044838f](https://github.com/informatievlaanderen/association-registry/commit/044838f3d6c439aaad8994a47953689d0b2ac987))

## [8.284.7](https://github.com/informatievlaanderen/association-registry/compare/v8.284.6...v8.284.7) (2025-12-23)


### Bug Fixes

* or-2942 register Persoonsgegevenstransformers on kbo sync ([454e634](https://github.com/informatievlaanderen/association-registry/commit/454e634f2c5a40891f0e6263bf4f70491d61eca9))

## [8.284.6](https://github.com/informatievlaanderen/association-registry/compare/v8.284.5...v8.284.6) (2025-12-23)


### Bug Fixes

* or-2942 also log loading vcode ([f00ef34](https://github.com/informatievlaanderen/association-registry/commit/f00ef34ea31b395c483ea89a74d1d868b57b7599))

## [8.284.5](https://github.com/informatievlaanderen/association-registry/compare/v8.284.4...v8.284.5) (2025-12-23)


### Bug Fixes

* or-2942 log vcodes from sync handler ([6264939](https://github.com/informatievlaanderen/association-registry/commit/6264939575cf725fb2e17efd08a8ae63e6a03521))

## [8.284.4](https://github.com/informatievlaanderen/association-registry/compare/v8.284.3...v8.284.4) (2025-12-23)


### Bug Fixes

* or-2942 extract query from event store ([1af4d08](https://github.com/informatievlaanderen/association-registry/commit/1af4d0858b91264151461c77265d926652a6570b))

## [8.284.3](https://github.com/informatievlaanderen/association-registry/compare/v8.284.2...v8.284.3) (2025-12-22)


### Bug Fixes

* or-2942 fix filter vzer only query ([7515504](https://github.com/informatievlaanderen/association-registry/commit/75155048ea39434b62284094bf7d9f5b0dc340a3))

## [8.284.2](https://github.com/informatievlaanderen/association-registry/compare/v8.284.1...v8.284.2) (2025-12-22)


### Bug Fixes

* or-2942 fix filter vcodes only ([d0d9755](https://github.com/informatievlaanderen/association-registry/commit/d0d975526042f47c195ef07a23285fd4567bc1a1))
* trigger deploy ([b03b9a3](https://github.com/informatievlaanderen/association-registry/commit/b03b9a3918526571bb2bbb021ef7f12a7a4396f2))

## [8.284.1](https://github.com/informatievlaanderen/association-registry/compare/v8.284.0...v8.284.1) (2025-12-19)


### Bug Fixes

* or-2942 hydrate to vcode after executing marten query ([0bc8d91](https://github.com/informatievlaanderen/association-registry/commit/0bc8d91722a4d8b14c37642b4bf29f9e0d49330e))

# [8.284.0](https://github.com/informatievlaanderen/association-registry/compare/v8.283.0...v8.284.0) (2025-12-19)


### Features

* or-2942 only sync overleden personen for vzer verenigingen ([cb80886](https://github.com/informatievlaanderen/association-registry/commit/cb80886ac5a8c54b4a234ff2848b274d3c01da45))

# [8.283.0](https://github.com/informatievlaanderen/association-registry/compare/v8.282.0...v8.283.0) (2025-12-18)


### Features

* or-2942 sync vertegenwoordiger met ksz ([c28b915](https://github.com/informatievlaanderen/association-registry/commit/c28b91566c77fccf816e9e0faf3505bb49a8be87))

# [8.282.0](https://github.com/informatievlaanderen/association-registry/compare/v8.281.0...v8.282.0) (2025-12-15)


### Features

* or-2938 add vertegenwoordigerPerVCodeDocument ([934c23e](https://github.com/informatievlaanderen/association-registry/commit/934c23e5a6cd02e013880a43ef564ccdead45bd4))
* or-2938 write controller to query vertegenwoordigers ([323ed3a](https://github.com/informatievlaanderen/association-registry/commit/323ed3a519404002ff4350475b7f855615b0ac5b))

# [8.281.0](https://github.com/informatievlaanderen/association-registry/compare/v8.280.2...v8.281.0) (2025-12-11)


### Features

* or-2938 rethrow task cancelled exception for magda calls and implement ksz sync vert bevestigd in projections ([92e92cb](https://github.com/informatievlaanderen/association-registry/commit/92e92cbc47b5a035ac5afb74813e7d4c778bfae1))

## [8.280.2](https://github.com/informatievlaanderen/association-registry/compare/v8.280.1...v8.280.2) (2025-12-11)


### Bug Fixes

* or-2938 add internal event for ksz sync vertegenwoordiger bevestigd ([b265162](https://github.com/informatievlaanderen/association-registry/commit/b265162d6528958508134ed355800c72523c9804))

## [8.280.1](https://github.com/informatievlaanderen/association-registry/compare/v8.280.0...v8.280.1) (2025-12-11)


### Bug Fixes

* or-2938 move schrijf vert in message to error queue after x retries ([47b4cbc](https://github.com/informatievlaanderen/association-registry/commit/47b4cbceea6514b14dc3545c97ca03a4211df30d))

# [8.280.0](https://github.com/informatievlaanderen/association-registry/compare/v8.279.1...v8.280.0) (2025-12-11)


### Bug Fixes

* or-2938 implement fallbacks for magda responses ([dfeb742](https://github.com/informatievlaanderen/association-registry/commit/dfeb742716cc1881315626620eeed95af9a76246))


### Features

* add migration script for missing wolverine 5 tables ([f6cb0ec](https://github.com/informatievlaanderen/association-registry/commit/f6cb0eca14f71ae2af17d03f744d361c5e4ff1ad))
* add wolverine schema to migrations ([3cfb572](https://github.com/informatievlaanderen/association-registry/commit/3cfb5729b2dbff4051207a6ae53915218a1fb506))
* fix migration tool making config.yaml in root ([1c0d89a](https://github.com/informatievlaanderen/association-registry/commit/1c0d89af336c428a002c27b36ca3db73e36fe2f8))
* or-2935 add hosted service for initialising registraties inschrijvingen ([90f9879](https://github.com/informatievlaanderen/association-registry/commit/90f9879138658cf9fa211b0956298bbe6684bdf3))
* or-2935 add validate insz middleware ([d0ad44c](https://github.com/informatievlaanderen/association-registry/commit/d0ad44ce623e573fd688644d482d9c23f0efa8df))
* or-2935 add wiremock for persoon endpoints ([e1ebd5c](https://github.com/informatievlaanderen/association-registry/commit/e1ebd5c2fbfe835d91c54634539932882874b27e))
* or-2935 apply ksz vertegenwoordiger sync events in projections ([9a69a8c](https://github.com/informatievlaanderen/association-registry/commit/9a69a8c2d1ad826b20507026b5ddd27a51ea0b88))
* or-2935 check if vertegenwoordiger is overleden when voegtoe ([7583b2b](https://github.com/informatievlaanderen/association-registry/commit/7583b2b6b754196372c3ca99dda44768263d521b))
* or-2935 fix magda tools project for geef persoon ([334b9ac](https://github.com/informatievlaanderen/association-registry/commit/334b9ac6ef35ad223c7b8be9d3aed38d45777d65))
* or-2935 implement geef persoon service ([d588e44](https://github.com/informatievlaanderen/association-registry/commit/d588e4421cdb960564e2aa7f4bd10807f6e69bc2))
* or-2935 implement geefpersoon validator ([4ae4291](https://github.com/informatievlaanderen/association-registry/commit/4ae42911899cffc681811f89fc23ce26afb1b9da))
* or-2935 magda reference refactor ([a6f6989](https://github.com/informatievlaanderen/association-registry/commit/a6f6989f01db13323990212b23a6e0b1123679bf))
* or-2935 make geefpersoon middleware return mapped PersonenUitKsz ([e87b6a3](https://github.com/informatievlaanderen/association-registry/commit/e87b6a3777c3fbe00f0920197fbf1afff105915b))
* or-2935 make geefpersoon middleware run calls concurrently ([22ff8de](https://github.com/informatievlaanderen/association-registry/commit/22ff8deaad3bd9369cd3712c852866c4bbc0b22a))
* or-2935 make registreer inschrijvingen queueu durable ([6a34260](https://github.com/informatievlaanderen/association-registry/commit/6a34260fb4c7d8f0a62cbb63a3529488586090f6))
* or-2935 set storage flags for magda client certificate os based ([d4f8ed8](https://github.com/informatievlaanderen/association-registry/commit/d4f8ed83f020960e655a000de2c535fc514ce98f))
* or-2935 split persoonsgegevens on ksz events ([94e683d](https://github.com/informatievlaanderen/association-registry/commit/94e683da70d83934169628a8adf28c571725aafe))
* or-2935 throw when overleden persoon when register vzer ([c74545c](https://github.com/informatievlaanderen/association-registry/commit/c74545c7924fa9db91b22ec23f0b1bd722466979))
* or-2935 unify error messages, move validators to magda client ([af7e5d9](https://github.com/informatievlaanderen/association-registry/commit/af7e5d9cd137ae536c3107086f948fadcdc7c82b))
* or-2938 implement schrijf vertegenwoordiger in handler ([1d10f3f](https://github.com/informatievlaanderen/association-registry/commit/1d10f3feb8163aba9bb80e9059c15f77420d88a9))
* or-2938 set up wolverine for durable initial registratie ksz ([b063669](https://github.com/informatievlaanderen/association-registry/commit/b0636699fb557984883751135fe923123d74df80))
* or-2946 add geefpersoon to magda test runner ([204e603](https://github.com/informatievlaanderen/association-registry/commit/204e603ad277b25e93f970cf83a203500a5e3ae8))
* or-2946 add magda test runner ([630c239](https://github.com/informatievlaanderen/association-registry/commit/630c23971dd742d624194b05c7fd1bb3d99b764c))
* or-2946 add registreerinschrijving 0200 ([1652eee](https://github.com/informatievlaanderen/association-registry/commit/1652eee23c8190c5188589c0f862face191868ec))

## [8.279.1](https://github.com/informatievlaanderen/association-registry/compare/v8.279.0...v8.279.1) (2025-12-01)


### Bug Fixes

* or-2950 add missing projection in admin.api ([26c6e22](https://github.com/informatievlaanderen/association-registry/commit/26c6e22e1dfa694d58040715ae55005eb7fb7019))
* or-2950 add necessary registrations on address sync ([2dece2c](https://github.com/informatievlaanderen/association-registry/commit/2dece2c9dbe483c81dfe1b966f396ce0a8c099a8))
* or-2950 register BewaartermijnDocument for admin api ([26c7216](https://github.com/informatievlaanderen/association-registry/commit/26c721692909729b9e3b77728f895d5eacd5a19b))

# [8.279.0](https://github.com/informatievlaanderen/association-registry/compare/v8.278.1...v8.279.0) (2025-11-27)


### Bug Fixes

* or-2950 create handler for starting bewaartermijn ([cb46bf9](https://github.com/informatievlaanderen/association-registry/commit/cb46bf933a884a3339e79d5d9740a467e6e26ed6))


### Features

* or-2950 calculate vervaldag for bewaartermijn handler ([1528fcb](https://github.com/informatievlaanderen/association-registry/commit/1528fcbf26d8039c7ef3edc89957e59cfb86c0bf))
* or-2950 finish bewaartermijnWerdGestart for verwijder vertegenwoordiger ([f64c6c8](https://github.com/informatievlaanderen/association-registry/commit/f64c6c89a2052ad5b84946bd1bc6cddbc9195412))
* or-2950 implement projection for bewaartermijnen ([e917f71](https://github.com/informatievlaanderen/association-registry/commit/e917f711edd0f55bc1f17ca969be6a739348182a))
* or-2950 send StartBewaartermijn command when verwijder vertegenwoordiger ([0eca0ca](https://github.com/informatievlaanderen/association-registry/commit/0eca0caf5affac1f06b847f221a06f8af74e2229))

## [8.278.1](https://github.com/informatievlaanderen/association-registry/compare/v8.278.0...v8.278.1) (2025-11-25)


### Bug Fixes

* or-2949 register document type VertegenwoordigerPersoonsgegevensDocument ([2c551eb](https://github.com/informatievlaanderen/association-registry/commit/2c551ebf2c3bd27439b560e97a0533e87f19d8e2))

# [8.278.0](https://github.com/informatievlaanderen/association-registry/compare/v8.277.2...v8.278.0) (2025-11-25)


### Bug Fixes

* or-2949 add more seed data, fix problems in vertegenwoordiger persoonsgegevens migration script ([a6f6dae](https://github.com/informatievlaanderen/association-registry/commit/a6f6dae6c671a121e470223ecb92b236b0fc6282))
* or-2949 change VertegenwoordigerPersoonsgegevens to VertegenwoordigerPersoonsgegevensDocument ([d8dcf93](https://github.com/informatievlaanderen/association-registry/commit/d8dcf93dc907ed1a6e7a99af413f043b8995a451))
* or-2949 dont await using when querysessionfunc on upcasters ([86c1b1f](https://github.com/informatievlaanderen/association-registry/commit/86c1b1fa9791150fb70ce08a2144dca9e3dcc8b2))
* or-2949 remove console writeline ([6a9e703](https://github.com/informatievlaanderen/association-registry/commit/6a9e703805d444518f002cf177425abb0fdc1445))
* or-2949 remove duplicate slack notification project ([f74b05e](https://github.com/informatievlaanderen/association-registry/commit/f74b05e33fac203b49109650f7e177b6610931f5))


### Features

* or-2949 add vertegenwoordigers persoonsgegevens ([79ef4bc](https://github.com/informatievlaanderen/association-registry/commit/79ef4bc2446fad4d2397d62a8cf90597fca4f011))
* or-2949 don't migrate kbo werd geregistreerd ([3a12310](https://github.com/informatievlaanderen/association-registry/commit/3a12310489ef028eb2e0091934958b45968c1a4c))
* or-2949 fix typo in migrations as well ([aaaf3d3](https://github.com/informatievlaanderen/association-registry/commit/aaaf3d30790bc7f58ed37ce7918f83e49d6bd5b8))
* or-2949 seed data on startup, add gdpr migration script ([8cc875b](https://github.com/informatievlaanderen/association-registry/commit/8cc875bd74205d0fa24a2d3b268d483b639c8331))
* or-2949 split persoongegevens from VertegenwoordigerWerdGewijzigdInKBO ([e9b76a2](https://github.com/informatievlaanderen/association-registry/commit/e9b76a24cf3fc9350f18e168867f29a3c59b4b7c))
* or-2949 split persoongegevens on vertegenwoordiger werd gewijzigd ([7036b9a](https://github.com/informatievlaanderen/association-registry/commit/7036b9a60fe82f34f8127cdaebdfd6c2e18272d5))
* or-2949 split persoongegevens on vertegenwoordiger werd verwijderd ([fcb6858](https://github.com/informatievlaanderen/association-registry/commit/fcb68584365bc709268687a2799553c5c0001d8d))
* or-2949 split persoonsgegevens from VertegenwoordigerWerdVerwijderdUitKBO ([38e8d05](https://github.com/informatievlaanderen/association-registry/commit/38e8d05993614a36a8fc5e0c211ba741fc1bee1b))
* or-2949 split persoonsgegevens on registratie vzer and introduce persoonsgegevens transformers ([a186479](https://github.com/informatievlaanderen/association-registry/commit/a18647997025de910360baba3a1f3b85e3e71b9f))
* or-2949 split persoonsgegevens on VertegenwoordigerWerdToegevoegdVanuitKBO ([ac7b64f](https://github.com/informatievlaanderen/association-registry/commit/ac7b64fc0b50aed3730ea8f97ec1f9686643f45e))
* or-2949 split persoonsgegevens on voegvertegenwoordigertoe ([6c3eb85](https://github.com/informatievlaanderen/association-registry/commit/6c3eb851d1f81fbfc1fc22071a51fc7e8f436026))
* or-2949 upgrade marten and wolverine ([bac37f4](https://github.com/informatievlaanderen/association-registry/commit/bac37f4932ba42869b18255a4494f69aef3e287a))

## [8.277.2](https://github.com/informatievlaanderen/association-registry/compare/v8.277.1...v8.277.2) (2025-10-28)


### Bug Fixes

* or-2958 dont add duplicate vertegenwoordiger on registreer kbo vereniging ([def4b5c](https://github.com/informatievlaanderen/association-registry/commit/def4b5cf15515cd3a8c5a254915af163f5e8c39d))

## [8.277.1](https://github.com/informatievlaanderen/association-registry/compare/v8.277.0...v8.277.1) (2025-10-27)


### Bug Fixes

* or-2958 distinct dubbele functiehouders ([403f168](https://github.com/informatievlaanderen/association-registry/commit/403f168b6773f7b8976f60fef4439482f94aafc6))

# [8.277.0](https://github.com/informatievlaanderen/association-registry/compare/v8.276.2...v8.277.0) (2025-10-21)


### Features

* or-2934 optional return kbo verenigingen for acm api ([5e4cf6a](https://github.com/informatievlaanderen/association-registry/commit/5e4cf6ab60dd382ec20dca10d2fc765171663bc1))

## [8.276.2](https://github.com/informatievlaanderen/association-registry/compare/v8.276.1...v8.276.2) (2025-10-21)


### Bug Fixes

* or-1847 remove empty values from kbo changes in historiek ([f25ef02](https://github.com/informatievlaanderen/association-registry/commit/f25ef02d3f5f66add653cffc103f021954c02f80))

## [8.276.1](https://github.com/informatievlaanderen/association-registry/compare/v8.276.0...v8.276.1) (2025-10-13)


### Bug Fixes

* or-1847 remove empty values from kbo changes in historiek ([aec8235](https://github.com/informatievlaanderen/association-registry/commit/aec82353b69be7256953dfd01cae5aae832b7a1d))

# [8.276.0](https://github.com/informatievlaanderen/association-registry/compare/v8.275.0...v8.276.0) (2025-10-07)


### Features

* or-1847 apply VertegenwoordigerWerdGewijzigdInKBO in projections ([7ad77f0](https://github.com/informatievlaanderen/association-registry/commit/7ad77f05c603168c0e5c1918d110b77718e68928))
* or-1847 apply VertegenwoordigerWerdToegevoegdVanuitKBO in projections ([56c22bb](https://github.com/informatievlaanderen/association-registry/commit/56c22bb8c64561233dd9115d01d0253940cdc57e))
* or-1847 implement VertegenwoordigerWerdVerwijderdUitKBO in projections ([b800b19](https://github.com/informatievlaanderen/association-registry/commit/b800b19d8c96b48c0b7d3d4fa6b3f2b0c44ec9a7))
* or-1847 implement wijzigingen for vertegenwoordigers from kbo sync ([4a16c64](https://github.com/informatievlaanderen/association-registry/commit/4a16c64f1b4e6022363bfe41f85f682f8525870e))
* or-1847 remove vertegenwoordigers when missing from kbo sync ([89c7200](https://github.com/informatievlaanderen/association-registry/commit/89c7200da7e101ee0ae017b18371a23120824181))
* or-1847 voeg vertegenwoordiger toe from kbo sync ([b260c03](https://github.com/informatievlaanderen/association-registry/commit/b260c03c7cbb5c0674ceaa28aa394b26280c50cc))

# [8.275.0](https://github.com/informatievlaanderen/association-registry/compare/v8.274.4...v8.275.0) (2025-10-02)


### Bug Fixes

* or-1733 remove temporary magda vertegenwoordigers section ([5fb9b02](https://github.com/informatievlaanderen/association-registry/commit/5fb9b02d752d94babe82e226b150f6d301eb1a44))


### Features

* or-1733 change request to get functies from geefOnderneming ([7cb99d3](https://github.com/informatievlaanderen/association-registry/commit/7cb99d3a73778552e7b79b2c795c635914e79a7d))
* or-1733 map vertegenwoordigers from functies magda get verenging ([9ff9e17](https://github.com/informatievlaanderen/association-registry/commit/9ff9e17f4885e4589a97c49df6650adde35e861b))

## [8.274.4](https://github.com/informatievlaanderen/association-registry/compare/v8.274.3...v8.274.4) (2025-10-01)


### Bug Fixes

* or-2928 also migrate anonymous types to KboNummerWerdGereserveerd ([1d1e6a0](https://github.com/informatievlaanderen/association-registry/commit/1d1e6a06edb55981667801d8feadf0ed034e7ea9))

## [8.274.3](https://github.com/informatievlaanderen/association-registry/compare/v8.274.2...v8.274.3) (2025-09-29)


### Bug Fixes

* or-1733 don't generate errors via autofixture for magda responses ([fd6aa48](https://github.com/informatievlaanderen/association-registry/commit/fd6aa4825a571d3cd3ca5e808472a4f6290f068c))
* or-1733 throw in case of repliek FOUT ([31070c9](https://github.com/informatievlaanderen/association-registry/commit/31070c9bf9e34e8bba651ad37fd2cf092e896c8c))

## [8.274.2](https://github.com/informatievlaanderen/association-registry/compare/v8.274.1...v8.274.2) (2025-09-24)


### Bug Fixes

* or-2888 use metadata from command instead of digitaal vlaanderen for rapporteer dubbels ([d34b3c9](https://github.com/informatievlaanderen/association-registry/commit/d34b3c9676d7d1c005ae7cd5967e28e19458de42))

## [8.274.1](https://github.com/informatievlaanderen/association-registry/compare/v8.274.0...v8.274.1) (2025-09-24)


### Bug Fixes

* or-2888 register powerbi exporters the right way ([879dbf6](https://github.com/informatievlaanderen/association-registry/commit/879dbf6716755371b209137e217d582eb2a6ee31))

# [8.274.0](https://github.com/informatievlaanderen/association-registry/compare/v8.273.0...v8.274.0) (2025-09-24)


### Features

* or-2888 add metadate to powerbi dubbeldetectie ([d4646b1](https://github.com/informatievlaanderen/association-registry/commit/d4646b1adcc7897a5052dd8055cac7d922114864))
* or-2888 allow rebuilding for powerbi dubbeldetectie ([c41b225](https://github.com/informatievlaanderen/association-registry/commit/c41b22511a7156308f2cf92b69c8e889dee4fb3a))
* or-2888 implement powerbi for dubbeldetectie ([3e450da](https://github.com/informatievlaanderen/association-registry/commit/3e450da471260da08141057bb7888b03970d14cc))
* or-2888 move logic to calculate bevestigingstoken to middleware ([a7d9837](https://github.com/informatievlaanderen/association-registry/commit/a7d983799f86666eb5dfa236a6295ab634c781a8))
* rapporteer dubbele verenigingen ([03bc888](https://github.com/informatievlaanderen/association-registry/commit/03bc88876de3f3e3bec671ee375303a1ecf3a1a7))

# [8.273.0](https://github.com/informatievlaanderen/association-registry/compare/v8.272.11...v8.273.0) (2025-09-22)


### Bug Fixes

* or-2888 introduce new object to hold token and key ([1cd056f](https://github.com/informatievlaanderen/association-registry/commit/1cd056fe866ed62bc2a0712ca588f887bc9a99c1))
* or-2888 mvp for denoting if registration skipped duplicates ([6f3b6ff](https://github.com/informatievlaanderen/association-registry/commit/6f3b6ff3a83bbeea5aeff46591505c39e060192c))
* or-2888 write duplicatieinfo to powerbi ([7c37116](https://github.com/informatievlaanderen/association-registry/commit/7c37116f31facd265217748614158c77e97f19ca))


### Features

* or-2888 add extra prop to denote duplicates skipped with token ([63f510c](https://github.com/informatievlaanderen/association-registry/commit/63f510c235555376e66d88e045c6e5cfd99b1d7e))
* write duplicate info to csvv ([976f06b](https://github.com/informatievlaanderen/association-registry/commit/976f06be67756182e3400a45f77671ac05ef5dba))

## [8.272.11](https://github.com/informatievlaanderen/association-registry/compare/v8.272.10...v8.272.11) (2025-09-17)


### Bug Fixes

* or-2876 register doc type postalnutslauinfo on public api ([91da1b6](https://github.com/informatievlaanderen/association-registry/commit/91da1b6dbb7a64ffea281be29269847729a71799))

## [8.272.10](https://github.com/informatievlaanderen/association-registry/compare/v8.272.9...v8.272.10) (2025-09-16)


### Bug Fixes

* or-2876 pregen marten for public api ([10fe3b8](https://github.com/informatievlaanderen/association-registry/commit/10fe3b85f8c0cd5665d1a0d94a514b02722e6d42))

## [8.272.9](https://github.com/informatievlaanderen/association-registry/compare/v8.272.8...v8.272.9) (2025-09-16)


### Bug Fixes

* or-2876 register document types for public api ([c7d7717](https://github.com/informatievlaanderen/association-registry/commit/c7d7717ce2461fb412c4c1459bcfd572e5a63e78))

## [8.272.8](https://github.com/informatievlaanderen/association-registry/compare/v8.272.7...v8.272.8) (2025-09-16)


### Bug Fixes

* or-2876 ci set public api migrations ([d770358](https://github.com/informatievlaanderen/association-registry/commit/d770358c01eb9c0c92f702d501bdeba151a4c176))
* or-2876 move projections to new project and register it for public api ([77a71e7](https://github.com/informatievlaanderen/association-registry/commit/77a71e77fc97325f12ec82dcf1f313ae2943e968))
* or-2876 remove comments in yml ([6276b75](https://github.com/informatievlaanderen/association-registry/commit/6276b753d533b1097db21ad4f3e278d93dd6ef8e))
* or-2876 remove comments in yml ([ddda64e](https://github.com/informatievlaanderen/association-registry/commit/ddda64eb944084230abef5f52f3edaf1e1c44fff))
* or-2876 set public api migrations in comment ([7143fc3](https://github.com/informatievlaanderen/association-registry/commit/7143fc33b7d869065b9a6b51d93635ff8413ba06))

## [8.272.7](https://github.com/informatievlaanderen/association-registry/compare/v8.272.6...v8.272.7) (2025-09-16)


### Bug Fixes

* or-2876 extract projections to project so admin api can register them ([9e64c4c](https://github.com/informatievlaanderen/association-registry/commit/9e64c4c8646b0f53fea218b4fee473bc870d99ab))
* or-2876 register doc types in admin api ([6f07146](https://github.com/informatievlaanderen/association-registry/commit/6f07146f72df715daa760a8ea265ba105defebaf))
* or-2876 remove dummy sql files and set typeloadmode back to dynamÃic on dev ([eb0bd40](https://github.com/informatievlaanderen/association-registry/commit/eb0bd40e7310386523a3ced6fabec4ab69ed7223))

## [8.272.6](https://github.com/informatievlaanderen/association-registry/compare/v8.272.5...v8.272.6) (2025-09-15)


### Bug Fixes

* or-2876 register beheerkbosynchistoriekgebeurtenisdocument ([e3e1368](https://github.com/informatievlaanderen/association-registry/commit/e3e136831b465a30fec4a217b118e4391ff83833))

## [8.272.5](https://github.com/informatievlaanderen/association-registry/compare/v8.272.4...v8.272.5) (2025-09-15)


### Bug Fixes

* or-2876 fix name public projection download artifactÃ ([7c98e2e](https://github.com/informatievlaanderen/association-registry/commit/7c98e2e896412c5ff53659b1721e36d424f4b570))
* or-2876 push acm migration image ([ef46f80](https://github.com/informatievlaanderen/association-registry/commit/ef46f809c982b745db5b0905936bed9c8de7a4a3))

## [8.272.4](https://github.com/informatievlaanderen/association-registry/compare/v8.272.3...v8.272.4) (2025-09-15)


### Bug Fixes

* or-2876 download right acm migration on ci ([54c50bb](https://github.com/informatievlaanderen/association-registry/commit/54c50bbc96a32b8f19c9c858a86d6c9e8c6f7d82))
* or-2876 move kbo sql to up folder ([9363a57](https://github.com/informatievlaanderen/association-registry/commit/9363a575e0982f92b8294470e6ffacdd39574bbf))

## [8.272.3](https://github.com/informatievlaanderen/association-registry/compare/v8.272.2...v8.272.3) (2025-09-15)


### Bug Fixes

* or-2876 set migration schemas right ([11108d6](https://github.com/informatievlaanderen/association-registry/commit/11108d6a9244fbe8e6a24f487eb988a40186d16c))
* or-2876 set right folder for migrations ([dce29e8](https://github.com/informatievlaanderen/association-registry/commit/dce29e82b64316d7606f629cd45aea2658b996d7))

## [8.272.2](https://github.com/informatievlaanderen/association-registry/compare/v8.272.1...v8.272.2) (2025-09-15)


### Bug Fixes

* or-2876 build connection string from individual env vars ([8d1912c](https://github.com/informatievlaanderen/association-registry/commit/8d1912ca96445b0fbf99ef6cc69856d1d929d2e9))
* or-2876 build connection string from individual env vars; also port ([f562c51](https://github.com/informatievlaanderen/association-registry/commit/f562c51ce3a97279ad2c365d6cc856513ccf9865))
* or-2876 fix end of line returns ([0503960](https://github.com/informatievlaanderen/association-registry/commit/0503960e95dc1ca03325324531962b47eaa06df9))
* or-2876 use constructed conn string ([c71f8f9](https://github.com/informatievlaanderen/association-registry/commit/c71f8f9060e3d6edcc8c711811de60bf8ccbec01))
* or-2876 use individual env vars for compose file ([dc5eb9a](https://github.com/informatievlaanderen/association-registry/commit/dc5eb9aa179375d3194e4d75b81b4b877eb1a824))
* or-2876 use individual env vars for github action tests ([ed26f92](https://github.com/informatievlaanderen/association-registry/commit/ed26f9286ad9a66d36be3afc089e408a667a35db))
* or-2876 use localhost ([aba0b95](https://github.com/informatievlaanderen/association-registry/commit/aba0b95fb504c9eaab6f250f2f77e7f0866b039b))

## [8.272.1](https://github.com/informatievlaanderen/association-registry/compare/v8.272.0...v8.272.1) (2025-09-15)


### Bug Fixes

* or-2876 remove non-existing artifact ([e72af06](https://github.com/informatievlaanderen/association-registry/commit/e72af062f660fcf5270aab0c25ff63765e756c30))

# [8.272.0](https://github.com/informatievlaanderen/association-registry/compare/v8.271.0...v8.272.0) (2025-09-11)


### Features

* or-2876 upload missing artefact ([f7bb93b](https://github.com/informatievlaanderen/association-registry/commit/f7bb93ba34c755f5c581551e84bd7035045aca69))

# [8.271.0](https://github.com/informatievlaanderen/association-registry/compare/v8.270.0...v8.271.0) (2025-09-11)


### Features

* or-2876 download and load all migration images ([1ccb354](https://github.com/informatievlaanderen/association-registry/commit/1ccb3540f543e43bcd6858a4508b0fde98fbbc0f))

# [8.270.0](https://github.com/informatievlaanderen/association-registry/compare/v8.269.0...v8.270.0) (2025-09-11)


### Features

* remove todo (and force build) ([6b26c12](https://github.com/informatievlaanderen/association-registry/commit/6b26c12b99b693b56117af90b6271fd8c35cc259))

# [8.269.0](https://github.com/informatievlaanderen/association-registry/compare/v8.268.8...v8.269.0) (2025-09-11)


### Features

* or-2876 introduce migrations ([c52c8d0](https://github.com/informatievlaanderen/association-registry/commit/c52c8d0981801bc1d43d25e4e038025fe0744ce3))

## [8.268.8](https://github.com/informatievlaanderen/association-registry/compare/v8.268.7...v8.268.8) (2025-09-04)


### Bug Fixes

* or-2903 disable secure marten logger when include error detail ([25c3154](https://github.com/informatievlaanderen/association-registry/commit/25c3154a8f060590e418450293c35d34ca54934b))

## [8.268.7](https://github.com/informatievlaanderen/association-registry/compare/v8.268.6...v8.268.7) (2025-09-04)


### Bug Fixes

* or-2903 remove start and stop deamon on rebuilds ([3e34989](https://github.com/informatievlaanderen/association-registry/commit/3e34989950d1df6a677fdf66de2f80a0d9404156))

## [8.268.6](https://github.com/informatievlaanderen/association-registry/compare/v8.268.5...v8.268.6) (2025-09-04)


### Bug Fixes

* or-2903 force build ([53a95f0](https://github.com/informatievlaanderen/association-registry/commit/53a95f0fed6b0ce1624d5adc8c6794c1cf9d9799))

## [8.268.5](https://github.com/informatievlaanderen/association-registry/compare/v8.268.4...v8.268.5) (2025-09-03)


### Bug Fixes

* or-2903 remove explicit registering kbo sync document ([259c652](https://github.com/informatievlaanderen/association-registry/commit/259c652f11ed7d010810b774b1391b1817667518))

## [8.268.4](https://github.com/informatievlaanderen/association-registry/compare/v8.268.3...v8.268.4) (2025-09-03)


### Bug Fixes

* or-2913 configure opent telemtry in admin api ([d9b6d5d](https://github.com/informatievlaanderen/association-registry/commit/d9b6d5d0ea562c8ad8af4e59587ea23f482030d5))

## [8.268.3](https://github.com/informatievlaanderen/association-registry/compare/v8.268.2...v8.268.3) (2025-09-03)


### Bug Fixes

* or-2903 set document tracking by id for kbo sync projection ([22d2fe9](https://github.com/informatievlaanderen/association-registry/commit/22d2fe9d90077fbb16fb0c051da1843ed5f4b225))

## [8.268.2](https://github.com/informatievlaanderen/association-registry/compare/v8.268.1...v8.268.2) (2025-09-03)


### Bug Fixes

* or-2914 use custom logger for marten logging ([f94cf0a](https://github.com/informatievlaanderen/association-registry/commit/f94cf0a8f5edaebf868fb3b673be17dfa8b61bce))

## [8.268.1](https://github.com/informatievlaanderen/association-registry/compare/v8.268.0...v8.268.1) (2025-09-03)


### Bug Fixes

* or-2903 tear down data on rebuild for kbo projection ([849eb22](https://github.com/informatievlaanderen/association-registry/commit/849eb22ad2675e7a6b68e2a77564ebe732be91a3))
* or-2914 disable sql logging ([af37f0f](https://github.com/informatievlaanderen/association-registry/commit/af37f0f31110cc50f5e9bedd52796315c44cde12))

# [8.268.0](https://github.com/informatievlaanderen/association-registry/compare/v8.267.3...v8.268.0) (2025-08-29)


### Bug Fixes

* or-2901 use newtonsoft for wolverine ([4f6e15b](https://github.com/informatievlaanderen/association-registry/commit/4f6e15ba89b959100ae47bb91307b22cb32b48b1))
* or-2907 get vcode for kbo through query raw events instead of stream ([54634a0](https://github.com/informatievlaanderen/association-registry/commit/54634a09338879972bf641e2c3c8808d9b9ed621))
* or-2911 unskip test, and skip waiting for null expectedseq ([e9cb8f3](https://github.com/informatievlaanderen/association-registry/commit/e9cb8f3c0d9f3292deb75755abbb5c82cafec4e8))


### Features

* or-2903 allow rebuilding kbo sync historiek ([87c3830](https://github.com/informatievlaanderen/association-registry/commit/87c3830f80a2a160029f2b711eb4a79f7c957ef9))
* or-2911 update marten and wolverine packages ([01e8079](https://github.com/informatievlaanderen/association-registry/commit/01e8079af157e68be034e435405819334d74a379))


### Reverts

* Revert "ci: set run pre merge tests to self hosted" ([d866e0e](https://github.com/informatievlaanderen/association-registry/commit/d866e0ef8e8c645c3a7f7594fab6dc5092dd2602))

## [8.267.3](https://github.com/informatievlaanderen/association-registry/compare/v8.267.2...v8.267.3) (2025-08-28)


### Bug Fixes

* or-2901 manually register BeheerKboSyncHistoriekGebeurtenisDocument because it doesn't get generated otherwise ([61f8ae1](https://github.com/informatievlaanderen/association-registry/commit/61f8ae16c2164d3387b9f9bdff7894737586f950))
* or-2970 reference marten db project and use configure settings ([1b5bf6e](https://github.com/informatievlaanderen/association-registry/commit/1b5bf6e94c0bfd8a52484abe6ca0c5ec18e4a4dd))

## [8.267.2](https://github.com/informatievlaanderen/association-registry/compare/v8.267.1...v8.267.2) (2025-08-27)


### Bug Fixes

* or-2901 add converter to support vcode in deadletter endpoints ([8f8c9a8](https://github.com/informatievlaanderen/association-registry/commit/8f8c9a832630dbb08b5c174568a278b6f2f9415c))

## [8.267.1](https://github.com/informatievlaanderen/association-registry/compare/v8.267.0...v8.267.1) (2025-08-27)


### Bug Fixes

* or-2901 don't throw if slack notification fails ([a216d61](https://github.com/informatievlaanderen/association-registry/commit/a216d6176be050b81a1f06119fc35bb3024a7fa5))
* or-2901 wait longer in e2e tests for beheer zoeken ([408852d](https://github.com/informatievlaanderen/association-registry/commit/408852daa99f1066ea2019f9f8d45c2e6f0b36bd))
* or-2901 wait longer in more retries ([3258bfc](https://github.com/informatievlaanderen/association-registry/commit/3258bfcc64c947c8b1b2c5ed763c787309cadd15))
* or-2901 wait longer in other retries as well ([8cc1f78](https://github.com/informatievlaanderen/association-registry/commit/8cc1f78dc31ad9667c0b976051bcf1d38e994c8f))

# [8.267.0](https://github.com/informatievlaanderen/association-registry/compare/v8.266.1...v8.267.0) (2025-08-26)


### Features

* force build ([6763de5](https://github.com/informatievlaanderen/association-registry/commit/6763de5b00fc1fdcd778f5222abcee2590391d5e))

## [8.266.1](https://github.com/informatievlaanderen/association-registry/compare/v8.266.0...v8.266.1) (2025-08-25)

# [8.266.0](https://github.com/informatievlaanderen/association-registry/compare/v8.265.2...v8.266.0) (2025-08-19)


### Features

* or-2730 enrich telemetry with api key ([6dd0c26](https://github.com/informatievlaanderen/association-registry/commit/6dd0c26968f4b67212bff548ab51f901d35dad5b))

## [8.265.2](https://github.com/informatievlaanderen/association-registry/compare/v8.265.1...v8.265.2) (2025-08-18)

## [8.265.1](https://github.com/informatievlaanderen/association-registry/compare/v8.265.0...v8.265.1) (2025-08-18)


### Bug Fixes

* or-2890 add explicit mapping for dates as text in lidmaatschappen properties ([d7ad8b4](https://github.com/informatievlaanderen/association-registry/commit/d7ad8b45505b5a73dd6eeb6176357cc3868c61e1))
* or-2890 throw on items that could not be indexed ([db9f8a5](https://github.com/informatievlaanderen/association-registry/commit/db9f8a5b424ca68901cb87985817ac1091565771))

# [8.265.0](https://github.com/informatievlaanderen/association-registry/compare/v8.264.1...v8.265.0) (2025-08-14)


### Bug Fixes

* or-2890 downgrade elastic to latest 8x version ([6ecacf5](https://github.com/informatievlaanderen/association-registry/commit/6ecacf5a3a8cdee4583fb76e20d155a3250f8b88))
* or-2894 extensions folder split up into responsibilites ([3945aa6](https://github.com/informatievlaanderen/association-registry/commit/3945aa6caadb678f8c651316d5c2f9ac9beb59ad))
* or-2894 move messages and commands for dubbelbeheer closer together ([9083d97](https://github.com/informatievlaanderen/association-registry/commit/9083d97cb64ad314bc694ff2f99f2d5f6b8519d8))
* or-2894 remove intermediary listener for ProbeerAdresTeMatchen ([cbc8320](https://github.com/informatievlaanderen/association-registry/commit/cbc8320e2817b490f3d9806098e3479dd6cdeec7))
* or-2894 set EnableDefaultCompileItems false ([1426dd3](https://github.com/informatievlaanderen/association-registry/commit/1426dd3d9bce610f360d973040edcb4298e956ad))


### Features

* or-2890 use Elastic.Clients.Elasticsearch instead of Nest ([a302a4d](https://github.com/informatievlaanderen/association-registry/commit/a302a4d11e286a251f996d2612689d6d1bb5e7a6))

## [8.264.1](https://github.com/informatievlaanderen/association-registry/compare/v8.264.0...v8.264.1) (2025-08-01)


### Bug Fixes

* or-2887 dont allow adres ontkoppeling when location does not have an adresid ([3dbfe72](https://github.com/informatievlaanderen/association-registry/commit/3dbfe7228faaeff4a15825778dc686ae90878a63))

# [8.264.0](https://github.com/informatievlaanderen/association-registry/compare/v8.263.3...v8.264.0) (2025-07-31)


### Features

* or-2867 log progress of MartenSubscription ([9d8875c](https://github.com/informatievlaanderen/association-registry/commit/9d8875c5efe06cc7cccc60915c6d2733976b29fa))

## [8.263.3](https://github.com/informatievlaanderen/association-registry/compare/v8.263.2...v8.263.3) (2025-07-31)


### Bug Fixes

* or-2889 only consume handled events ([28d2389](https://github.com/informatievlaanderen/association-registry/commit/28d2389bae9d30e88733eb5c4f05d5d0574165b1))
* or-2889 register all eventtypes for projections ([31c9f47](https://github.com/informatievlaanderen/association-registry/commit/31c9f479b6d6adb4edee08fecd5cebdea4a1570c))
* skip failing flaky tests ([c3ea8be](https://github.com/informatievlaanderen/association-registry/commit/c3ea8beee6257742f90f091ca3d1b5f5c40ba761))

## [8.263.2](https://github.com/informatievlaanderen/association-registry/compare/v8.263.1...v8.263.2) (2025-07-31)

## [8.263.1](https://github.com/informatievlaanderen/association-registry/compare/v8.263.0...v8.263.1) (2025-07-30)


### Bug Fixes

* or-2889 upcast old tombstone marten event ([b0d3fa7](https://github.com/informatievlaanderen/association-registry/commit/b0d3fa79d67d8c7a5f8a90cdd84193d72e5b081b))

# [8.263.0](https://github.com/informatievlaanderen/association-registry/compare/v8.262.8...v8.263.0) (2025-07-29)


### Features

* or-2079 consume elastic projections in batches ([abd070f](https://github.com/informatievlaanderen/association-registry/commit/abd070f33b20fee22d1a40f2ebaceec6c7262d1f))

## [8.262.8](https://github.com/informatievlaanderen/association-registry/compare/v8.262.7...v8.262.8) (2025-07-25)


### Reverts

* Revert "fix: or-2858 use sendasync for nightly address sync" ([03d7b98](https://github.com/informatievlaanderen/association-registry/commit/03d7b98f2d2ebb97beced5de68b24af7598a9e72))

## [8.262.7](https://github.com/informatievlaanderen/association-registry/compare/v8.262.6...v8.262.7) (2025-07-24)


### Bug Fixes

* or-2858 use sendasync for nightly address sync ([fed629e](https://github.com/informatievlaanderen/association-registry/commit/fed629e86d96996d5489493169b6c966c021dbd4))

## [8.262.6](https://github.com/informatievlaanderen/association-registry/compare/v8.262.5...v8.262.6) (2025-07-24)


### Bug Fixes

* or-2858 retry get adres by id from grar on too many requests ([93f2a56](https://github.com/informatievlaanderen/association-registry/commit/93f2a56c658515bafc0190413a239db9a669adbf))

## [8.262.5](https://github.com/informatievlaanderen/association-registry/compare/v8.262.4...v8.262.5) (2025-07-24)


### Bug Fixes

* or-2858 fix nachtelijke adres sync ([e451bee](https://github.com/informatievlaanderen/association-registry/commit/e451bee547feff3f1a264c632776138136fde114))

## [8.262.4](https://github.com/informatievlaanderen/association-registry/compare/v8.262.3...v8.262.4) (2025-07-23)


### Bug Fixes

* or-2810 add logging to postman runs ([16b4d62](https://github.com/informatievlaanderen/association-registry/commit/16b4d6288296439902f0d9972d86d1a3cfe2befd))
* or-2810 fix typo ([e394804](https://github.com/informatievlaanderen/association-registry/commit/e3948045455245887330268f605bc17964cbc7a4))

## [8.262.3](https://github.com/informatievlaanderen/association-registry/compare/v8.262.2...v8.262.3) (2025-07-22)


### Bug Fixes

* or-2877 distinct on duplicate adresses when adding them to verrijkte adressen dictionary ([9c90339](https://github.com/informatievlaanderen/association-registry/commit/9c9033975bd1eec37c84653f5ef71e4b0164fd48))
* or-2887 throw when address from grar is inactive on register association ([8c068b5](https://github.com/informatievlaanderen/association-registry/commit/8c068b524a14767fb32c5213515d071599c570e5))

## [8.262.2](https://github.com/informatievlaanderen/association-registry/compare/v8.262.1...v8.262.2) (2025-07-22)


### Bug Fixes

* or-2880 make sure to project AdresWerdOvergenomenUitAdressenregister on location changes ([8eb2c93](https://github.com/informatievlaanderen/association-registry/commit/8eb2c938e727a9839f016eb127c60e966c20fa70))

## [8.262.1](https://github.com/informatievlaanderen/association-registry/compare/v8.262.0...v8.262.1) (2025-07-22)


### Bug Fixes

* or-2879 enroll session to outbox for middleware handlers ([ab3b17c](https://github.com/informatievlaanderen/association-registry/commit/ab3b17c116c02e931ef19ad6664db2fb53d883bc))
* or-2882 allow changes after adresmatch events ([dcefdc9](https://github.com/informatievlaanderen/association-registry/commit/dcefdc9a68402ffabf1500dc114b79639ce95d92))

# [8.262.0](https://github.com/informatievlaanderen/association-registry/compare/v8.261.4...v8.262.0) (2025-07-17)


### Bug Fixes

* or-2867 fix acm documentation and set version nr on all api's ([eebe484](https://github.com/informatievlaanderen/association-registry/commit/eebe4849fefe8c847f8be65066266b8ad3c91033))
* or-2874 only check for duplicates when there are addresses on registration ([0bad18f](https://github.com/informatievlaanderen/association-registry/commit/0bad18f9ef9a2c49f5c7e7cc96246e32fcdb59ab))


### Features

* or-2867 make build pipeline shell files executable ([c85d19b](https://github.com/informatievlaanderen/association-registry/commit/c85d19b5eac1b2de4746ab3be707349fab569abd))

## [8.261.4](https://github.com/informatievlaanderen/association-registry/compare/v8.261.3...v8.261.4) (2025-07-16)


### Bug Fixes

* or-2867 disable pregen marten on public api workflow ([2fbc45a](https://github.com/informatievlaanderen/association-registry/commit/2fbc45ab9aad0f5b7587503fba554b49e3647139))
* or-2867 rollback marten configuration ([a0e0a73](https://github.com/informatievlaanderen/association-registry/commit/a0e0a733a44e351d1c5c412284e66f84a109b7fe))
* or-2867 set pregren true on public api github step ([588770e](https://github.com/informatievlaanderen/association-registry/commit/588770ebd372f89293e0307cde846e0918b04bda))

## [8.261.3](https://github.com/informatievlaanderen/association-registry/compare/v8.261.2...v8.261.3) (2025-07-15)


### Bug Fixes

* or-2867 add document type PubliekVerenigingSequenceDocument on public api ([dc47470](https://github.com/informatievlaanderen/association-registry/commit/dc474705a44626bb719c084a057b0d19bc24b073))
* or-2867 ci use files from buildpipeline nuget packages directly ([1de133e](https://github.com/informatievlaanderen/association-registry/commit/1de133e512d9b87e27771ad1a2d9ec6c55a888e0))

## [8.261.2](https://github.com/informatievlaanderen/association-registry/compare/v8.261.1...v8.261.2) (2025-07-15)


### Bug Fixes

* or-2867 regen before building admin on ci ([5ce10d1](https://github.com/informatievlaanderen/association-registry/commit/5ce10d1bdbd816fd600bf9e7ab09ebb4b71563fc))
* or-2867 register document type postal nuts lau info ([710b412](https://github.com/informatievlaanderen/association-registry/commit/710b412270030843785eb7a83bf7a8622700edf4))

## [8.261.1](https://github.com/informatievlaanderen/association-registry/compare/v8.261.0...v8.261.1) (2025-07-15)


### Bug Fixes

* or-2867 ci dotnet restore for publish to atlassian ([4e9e919](https://github.com/informatievlaanderen/association-registry/commit/4e9e9198752159bc136a22beb7b7f354616ca5c7))

# [8.261.0](https://github.com/informatievlaanderen/association-registry/compare/v8.260.0...v8.261.0) (2025-07-15)


### Bug Fixes

* or-2867 let admin api set the db config ([1869dad](https://github.com/informatievlaanderen/association-registry/commit/1869dad569a0c513814d143e985ab2e350c8368b))
* or-2867 use build pipeline nuget package to call jira/confl scripts ([a172c7c](https://github.com/informatievlaanderen/association-registry/commit/a172c7c53a92210c637835c2ea935d9076ddcdcd))


### Features

* or-2867 make each host responsible for their db changes ([aa7409d](https://github.com/informatievlaanderen/association-registry/commit/aa7409dfdd68b5fb0096de38fdec7b016d670022))

# [8.260.0](https://github.com/informatievlaanderen/association-registry/compare/v8.259.0...v8.260.0) (2025-07-14)


### Bug Fixes

* or-2867 setup .net core for semantic release step ([7702dfb](https://github.com/informatievlaanderen/association-registry/commit/7702dfb686f54653ea52463a8e398833c2f7a2c8))
* or-2867 use dotnet 9 in build image and docker files ([93ea163](https://github.com/informatievlaanderen/association-registry/commit/93ea163ee9bbeee7417487fe3c0acc71b35dd64b))


### Features

* or-2867 declare dynamodb dependency explicitly because of version conflicts ([26bf522](https://github.com/informatievlaanderen/association-registry/commit/26bf52203a5d06feb6e7ee0ae898e038d3645949))
* or-2867 modernize application ([3624af1](https://github.com/informatievlaanderen/association-registry/commit/3624af1365cd941b5b78e99e7eaad01e763d6a52))

# [8.259.0](https://github.com/informatievlaanderen/association-registry/compare/v8.258.0...v8.259.0) (2025-07-08)


### Features

* or-2867 remove paket and use nugeet ([2c8f4d1](https://github.com/informatievlaanderen/association-registry/commit/2c8f4d13aa8c1e6fca307223ef623e1a90bec53c))
* or-2871 use regular stream as well to check if kbo association exists ([7993ac7](https://github.com/informatievlaanderen/association-registry/commit/7993ac7994d8a6d775e0f92105e89f0ed09394bc))

# [8.258.0](https://github.com/informatievlaanderen/association-registry/compare/v8.257.0...v8.258.0) (2025-07-02)


### Features

* or-2808 add superadmin endpoint for retrieving locaties without adresmatch ([abcf762](https://github.com/informatievlaanderen/association-registry/commit/abcf762a04998e6da3a5abf0ac58889c58d9e160))

# [8.257.0](https://github.com/informatievlaanderen/association-registry/compare/v8.256.0...v8.257.0) (2025-07-01)


### Features

* or-2823 allow sorting by _score ([e695668](https://github.com/informatievlaanderen/association-registry/commit/e695668b95e8e79161883d6da483daa6a273fc60))

# [8.256.0](https://github.com/informatievlaanderen/association-registry/compare/v8.255.0...v8.256.0) (2025-07-01)


### Features

* or-2538 implement duplicate detection middleware ([fe8164b](https://github.com/informatievlaanderen/association-registry/commit/fe8164b84afa899b432228b655992b2879e3aa10))
* or-2538 implement duplicate detection middleware with enriched locaties ([dca8b80](https://github.com/informatievlaanderen/association-registry/commit/dca8b804b31c10d17f231e916f0f0318825bff43))
* or-2538 implement middleware to fetch grar addresses by id ([79521fa](https://github.com/informatievlaanderen/association-registry/commit/79521fa90874473f0d3729f34b4e9e24cdda74ff))
* or-2862 allow more time for flush ([5495c89](https://github.com/informatievlaanderen/association-registry/commit/5495c89e0653c65ae9e4233e6edb40c03c595786))

# [8.255.0](https://github.com/informatievlaanderen/association-registry/compare/v8.254.1...v8.255.0) (2025-06-26)


### Features

* or-2862 allow kbo sync lambda to run locally ([9fda6ff](https://github.com/informatievlaanderen/association-registry/commit/9fda6ffda43b441c025cb5a7c052ebbf88dc1c64))
* or-2862 clean up kbo sync metrics ([972d970](https://github.com/informatievlaanderen/association-registry/commit/972d970d1576fae1fb84916095ffcfbd93ee598e))
* or-2862 record failure even without vcode ([3a18f58](https://github.com/informatievlaanderen/association-registry/commit/3a18f58de49c845cc77dd9f9960cde8f83f2e7b8))

## [8.254.1](https://github.com/informatievlaanderen/association-registry/compare/v8.254.0...v8.254.1) (2025-06-25)

# [8.254.0](https://github.com/informatievlaanderen/association-registry/compare/v8.253.0...v8.254.0) (2025-06-24)


### Features

* or-2862 change how otlp config is being loaded ([491220a](https://github.com/informatievlaanderen/association-registry/commit/491220ad0c8d51a7725c4cb4beb6f722f006c353))

# [8.253.0](https://github.com/informatievlaanderen/association-registry/compare/v8.252.0...v8.253.0) (2025-06-24)


### Features

* or-2862 remove es health checks ([0c843b7](https://github.com/informatievlaanderen/association-registry/commit/0c843b79e840db72615e14db77d1f81df7d2e927))

# [8.252.0](https://github.com/informatievlaanderen/association-registry/compare/v8.251.0...v8.252.0) (2025-06-23)


### Features

* or-2862 add more logging to kbo sync otel setup ([475d84c](https://github.com/informatievlaanderen/association-registry/commit/475d84ca19145002e4795abfcd83ad5fe77c593c))

# [8.251.0](https://github.com/informatievlaanderen/association-registry/compare/v8.250.0...v8.251.0) (2025-06-23)


### Features

* or-2862 use http protocol ([52aef6f](https://github.com/informatievlaanderen/association-registry/commit/52aef6fd2c6fdc68937227d18a7b95c994d50364))

# [8.250.0](https://github.com/informatievlaanderen/association-registry/compare/v8.249.0...v8.250.0) (2025-06-23)


### Features

* or-2862 improve telemetry setup ([c283750](https://github.com/informatievlaanderen/association-registry/commit/c2837505ade4727d26fb4d812f041729ed57a903))

# [8.249.0](https://github.com/informatievlaanderen/association-registry/compare/v8.248.0...v8.249.0) (2025-06-23)


### Features

* or-2862 no more manual envelope ([4d4bfdf](https://github.com/informatievlaanderen/association-registry/commit/4d4bfdfd5f320493c767b83cc17357a72f5a27c9))
* or-2862 no more manual envelope, add more logging ([20842db](https://github.com/informatievlaanderen/association-registry/commit/20842db75b96501c4fb9823f8f704fe13cce3652))

# [8.248.0](https://github.com/informatievlaanderen/association-registry/compare/v8.247.0...v8.248.0) (2025-06-23)


### Features

* or-2862 add more telemetry around kbo syncs ([611b76d](https://github.com/informatievlaanderen/association-registry/commit/611b76d16167f3b5e40a33bfa3c627e10a778991))

# [8.247.0](https://github.com/informatievlaanderen/association-registry/compare/v8.246.1...v8.247.0) (2025-06-19)


### Features

* or-2862 add elasticsearch to health checks ([041be93](https://github.com/informatievlaanderen/association-registry/commit/041be939d0cd8c4121424f9e0b6884b10cc39965))
* or-2862 add marten health checks to public api ([5dddcd4](https://github.com/informatievlaanderen/association-registry/commit/5dddcd489a038cf7f0840e6d0782d6d1e4a602f2))
* or-2862 add Marten.AspnetCore ([7b05095](https://github.com/informatievlaanderen/association-registry/commit/7b0509594b1eb97a830be5b7076db7896be07b8d))

## [8.246.1](https://github.com/informatievlaanderen/association-registry/compare/v8.246.0...v8.246.1) (2025-06-16)


### Bug Fixes

* or-2627 remove duplicate line json ld ([57bdc22](https://github.com/informatievlaanderen/association-registry/commit/57bdc226fdfa3efd31f3dbfe08fb4f2133d1ea1c))
* or-2627 remove list from corresponderende vcodes json ld ([8e0c015](https://github.com/informatievlaanderen/association-registry/commit/8e0c0153186662c5ef979aaac517280e30830bdf))

# [8.246.0](https://github.com/informatievlaanderen/association-registry/compare/v8.245.4...v8.246.0) (2025-06-13)


### Features

* or-2627 add json-ld for corr. vcodes and isDubbelVan ([fe00908](https://github.com/informatievlaanderen/association-registry/commit/fe009087f947bef50680bb05c63484bcfadeace4))

## [8.245.4](https://github.com/informatievlaanderen/association-registry/compare/v8.245.3...v8.245.4) (2025-06-13)


### Bug Fixes

* don't log for 0 max sequence, since it's always 0 b/o quickappend ([04edaec](https://github.com/informatievlaanderen/association-registry/commit/04edaec93876a6f9b76379b069d8c9f851e311b5))
* or-2856 gebruik analyzers in beheer zoeken ([62dbd0a](https://github.com/informatievlaanderen/association-registry/commit/62dbd0a89648542b4d01a48b56d4ca1a09b37495))

## [8.245.3](https://github.com/informatievlaanderen/association-registry/compare/v8.245.2...v8.245.3) (2025-06-10)


### Bug Fixes

* explicitly define lightweight sessions as default ([885a9ef](https://github.com/informatievlaanderen/association-registry/commit/885a9ef7f91c30a4bca574b2fac0015a15293503))

## [8.245.2](https://github.com/informatievlaanderen/association-registry/compare/v8.245.1...v8.245.2) (2025-06-10)


### Bug Fixes

* or-2855 fix searching on roepnaam in beheer zoeken ([d99b9b1](https://github.com/informatievlaanderen/association-registry/commit/d99b9b19f84a7c1051dcae55ebed32d999eb182a))

## [8.245.1](https://github.com/informatievlaanderen/association-registry/compare/v8.245.0...v8.245.1) (2025-06-06)


### Bug Fixes

* or-2855 add analyzer to roepnaam ([0376dee](https://github.com/informatievlaanderen/association-registry/commit/0376dee53d0d1e6b6bc17bd15df536a0cbb56a80))

# [8.245.0](https://github.com/informatievlaanderen/association-registry/compare/v8.244.0...v8.245.0) (2025-06-05)


### Bug Fixes

* remove api swagger docs from public get all ([1ab511f](https://github.com/informatievlaanderen/association-registry/commit/1ab511fd9b7000ac6a6ae571553a8a887e22c179))


### Features

* or-2854 add swagger docs for searching on geotags ([fb5879b](https://github.com/informatievlaanderen/association-registry/commit/fb5879b40f6471ec479948210e45fe43d40753ce))

# [8.244.0](https://github.com/informatievlaanderen/association-registry/compare/v8.243.0...v8.244.0) (2025-06-04)


### Bug Fixes

* or-2848 add geotags to admin projection ([eecf825](https://github.com/informatievlaanderen/association-registry/commit/eecf8257b6e3b2a01bb29ee90ff4a584859fb2b6))


### Features

* or-2822 implement geotag query in admin search ([5227367](https://github.com/informatievlaanderen/association-registry/commit/522736731ce85ea6ba4038b7b7ec96b1a8f4e83d))

# [8.243.0](https://github.com/informatievlaanderen/association-registry/compare/v8.242.1...v8.243.0) (2025-06-04)


### Bug Fixes

* or-2818 only update metadadata ([90c805f](https://github.com/informatievlaanderen/association-registry/commit/90c805fe42bc4485d01350ce2424cd7a275dffe2))
* or-2818 remove herbereken geotags from adresmatch handelr ([37bbba6](https://github.com/informatievlaanderen/association-registry/commit/37bbba6438e6df3050145491e3041df6ce133d56))
* or-2848 be more precise about when we calculate geotags with werkingsgebieden ([8480fd2](https://github.com/informatievlaanderen/association-registry/commit/8480fd2f73437fbcd226d051a9cb25eee9bfd1ce))


### Features

* or-2818 implement GeotagsWerdenBepaald in powerbi ([35cd755](https://github.com/informatievlaanderen/association-registry/commit/35cd75536637c20b618f71fe592c8be926e9ff46))
* or-2820 dont add another event if geotags calculation does not result in differences ([5d30b96](https://github.com/informatievlaanderen/association-registry/commit/5d30b96e8e937c2c6ed8e911dc5a20e071aa6e05))

## [8.242.1](https://github.com/informatievlaanderen/association-registry/compare/v8.242.0...v8.242.1) (2025-06-03)


### Bug Fixes

* or-2820 don't use command locations cuz they don't have location ids ([de6a51a](https://github.com/informatievlaanderen/association-registry/commit/de6a51aad8d72274ecf3da4e81e3f27614fad27a))

# [8.242.0](https://github.com/informatievlaanderen/association-registry/compare/v8.241.0...v8.242.0) (2025-06-03)


### Features

* or-2820 add more logging to geotag mig service ([6602079](https://github.com/informatievlaanderen/association-registry/commit/660207993479e627b302ea12e4e15ece81c035da))
* or-2820 also migrate dubbele and verwijderde verenigingen ([5df2393](https://github.com/informatievlaanderen/association-registry/commit/5df23939ff7fbfbc55c13ddf3b62b2c0fc8fa0eb))

# [8.241.0](https://github.com/informatievlaanderen/association-registry/compare/v8.240.0...v8.241.0) (2025-05-28)


### Bug Fixes

* or-2818 make port static again ([1f7cd54](https://github.com/informatievlaanderen/association-registry/commit/1f7cd546949a7fa5225a06a2ce33b3a5b8c3613d))
* or-2818 rename identificatie in tests ([d7e8138](https://github.com/informatievlaanderen/association-registry/commit/d7e81383432164889ea01d1a71df1992618602ab))
* or-2818 rename to dutch ([1376735](https://github.com/informatievlaanderen/association-registry/commit/1376735ae06c482c97e3d0de959599cc7ed0daa4))
* or-2818 take in address details first before calculating geotags ([885b2df](https://github.com/informatievlaanderen/association-registry/commit/885b2dfd791acbe2aaaa9ef73d7582d9b0adabc0))


### Features

* or-2818 rewrite geotag migration service ([bff7d04](https://github.com/informatievlaanderen/association-registry/commit/bff7d041b53668c91d1daa5dfce39582b72313df))
* or-2818 use background service with health checks ([9a0bc3f](https://github.com/informatievlaanderen/association-registry/commit/9a0bc3fe7c5bd4ce9503767fb58b48f274ec63ec))

# [8.240.0](https://github.com/informatievlaanderen/association-registry/compare/v8.239.0...v8.240.0) (2025-05-22)


### Bug Fixes

* or-2821 set postcodes in geotags when not found in nuts lau info ([1a6dd9d](https://github.com/informatievlaanderen/association-registry/commit/1a6dd9def01b7b7fa543562a4cbf848ff7369ff6))


### Features

* or-2821 add geotag init svc ([4215f76](https://github.com/informatievlaanderen/association-registry/commit/4215f7604f00a8d5f42feb0423a487e2076e7945))
* or-2821 allow calculating geotags on werkingsgebieden ([f27f37d](https://github.com/informatievlaanderen/association-registry/commit/f27f37dc03afd333a311b5ec59f5f909706b13a6))
* or-2821 rename properties PostalNutsLauInfo ([fe80071](https://github.com/informatievlaanderen/association-registry/commit/fe800711a01d2a4ef430687160827e55e46bd4b2))
* or-2821 simplify GeotagsInitialisationService ([4731a58](https://github.com/informatievlaanderen/association-registry/commit/4731a58ad66aadf8c77ffa850340ee82866f7686))
* or-2821 wip geotag initialisation ([cb69f01](https://github.com/informatievlaanderen/association-registry/commit/cb69f01fdb945b3c4af6ab692938cccc59109ca3))

# [8.239.0](https://github.com/informatievlaanderen/association-registry/compare/v8.238.1...v8.239.0) (2025-05-21)


### Bug Fixes

* or-2829 make command metadata less static ([e5f0e02](https://github.com/informatievlaanderen/association-registry/commit/e5f0e02fa52fca44cfc79dd7632c6cf1e319ee53))


### Features

* or-2818 implement geotag calculate service ([0aeee30](https://github.com/informatievlaanderen/association-registry/commit/0aeee30e0331d77177e9be8a6ac2653dea992538))
* or-2818 implement geotags on registreer vzer ([eafbd0a](https://github.com/informatievlaanderen/association-registry/commit/eafbd0ad22dcb760b911b870adc6bc5253eda15c))
* or-2818 implement GeotagsWerdenBepaald in publiek zoeken ([1c35c47](https://github.com/informatievlaanderen/association-registry/commit/1c35c47a56848e11f6dc5102fc6860a6da5a65d5))
* or-2818 normalize geotags with regular normalizer ([74a625e](https://github.com/informatievlaanderen/association-registry/commit/74a625e09bdc09b9cc2d1973fbdb2960fd57c9d4))

## [8.238.1](https://github.com/informatievlaanderen/association-registry/compare/v8.238.0...v8.238.1) (2025-05-16)


### Bug Fixes

* or-2744 remove documentation from publiek get all ([5d9b704](https://github.com/informatievlaanderen/association-registry/commit/5d9b704965cf6f566a38009a28a3886de121d9f9))

# [8.238.0](https://github.com/informatievlaanderen/association-registry/compare/v8.237.1...v8.238.0) (2025-05-16)


### Bug Fixes

* **admin-proj:** or-2802 always use update document to prevent accidental reset of boolean properties ([b957655](https://github.com/informatievlaanderen/association-registry/commit/b9576555c593f1542d798139bfac20bea6bb491e))
* or-2784 return unexpected aggregate version when loading an aggregate with higher version ([6287933](https://github.com/informatievlaanderen/association-registry/commit/62879339d10e2fc201a715ccbdf3896edd3048cc))
* or-2802 always use update document to prevent accidental reset of boolean properties ([835baf3](https://github.com/informatievlaanderen/association-registry/commit/835baf39e88efb3e93db2b710165ef9b0e71cade))


### Features

* or-2794 clarify which endpoints dont need an api key in public api ([27ad0db](https://github.com/informatievlaanderen/association-registry/commit/27ad0db89d3911d3a7cc55e581d469587438bdd6))

## [8.237.1](https://github.com/informatievlaanderen/association-registry/compare/v8.237.0...v8.237.1) (2025-05-06)


### Bug Fixes

* or-2406 use quickappend and savenew consistently ([cbfbd3c](https://github.com/informatievlaanderen/association-registry/commit/cbfbd3c4e2b63a1d9e43386bbe9d760699e682e2))

# [8.237.0](https://github.com/informatievlaanderen/association-registry/compare/v8.236.0...v8.237.0) (2025-05-06)


### Bug Fixes

* or-2406 use new way of saving registration events ([559f838](https://github.com/informatievlaanderen/association-registry/commit/559f83812cf6f3a0af10eaad1838aa4982ea72be))


### Features

* or-2406 log pending database changes ([8899016](https://github.com/informatievlaanderen/association-registry/commit/88990161713c8721285c70a4e096f466308d5a78))

# [8.236.0](https://github.com/informatievlaanderen/association-registry/compare/v8.235.1...v8.236.0) (2025-05-06)


### Bug Fixes

* or-2406 use aggregate version when checking for concurrency conflicts ([1b0f669](https://github.com/informatievlaanderen/association-registry/commit/1b0f669a490a69aef07e30dee866bfb67b307406))


### Features

* or-2406 add error detail logging for db queries ([663f65d](https://github.com/informatievlaanderen/association-registry/commit/663f65dc9665b3089016208e6df395ed40f7cde8))
* or-2406 add metric for logging aggregate loaded with or without exp version ([d423bdb](https://github.com/informatievlaanderen/association-registry/commit/d423bdbb4ef7500080e7f250e05f9ee04cb68c79))

## [8.235.1](https://github.com/informatievlaanderen/association-registry/compare/v8.235.0...v8.235.1) (2025-04-30)


### Bug Fixes

* or-2813 undo removing configure kafka consumer ([60c2401](https://github.com/informatievlaanderen/association-registry/commit/60c2401ef13ca344ccce107f9c378260cab19e9b))

# [8.235.0](https://github.com/informatievlaanderen/association-registry/compare/v8.234.1...v8.235.0) (2025-04-29)


### Bug Fixes

* or-2385 set subtype to default on registration and migration in acm ([0ffbb44](https://github.com/informatievlaanderen/association-registry/commit/0ffbb44a154c5566221ec1f19742502a067536e7))


### Features

* or-2813 dont run vzer migration on startup ([d90327d](https://github.com/informatievlaanderen/association-registry/commit/d90327df421bca2c7a1436be4fb149a1946b4fc3))

## [8.234.1](https://github.com/informatievlaanderen/association-registry/compare/v8.234.0...v8.234.1) (2025-04-24)


### Bug Fixes

* or-2792 set subtype to default on register and migrate in state ([d084909](https://github.com/informatievlaanderen/association-registry/commit/d084909173c2fda91639ab86e4342ab8570d0aa8))

# [8.234.0](https://github.com/informatievlaanderen/association-registry/compare/v8.233.1...v8.234.0) (2025-04-24)


### Bug Fixes

* search sorting on nested fields ([7a12130](https://github.com/informatievlaanderen/association-registry/commit/7a12130197e10db23b2870fb9dfdbf2232ce54fe))


### Features

* or-2798 log domain exceptions at information level ([5918437](https://github.com/informatievlaanderen/association-registry/commit/5918437208e5b3f4e2ab5421277151cc59a55e2a))

## [8.233.1](https://github.com/informatievlaanderen/association-registry/compare/v8.233.0...v8.233.1) (2025-04-24)


### Bug Fixes

* or-2385 locaties zonder adres match verwijderde handles verenigingen properly ([4943d6d](https://github.com/informatievlaanderen/association-registry/commit/4943d6dc2408a340514c6941c94f6861351844b0))

# [8.233.0](https://github.com/informatievlaanderen/association-registry/compare/v8.232.1...v8.233.0) (2025-04-23)


### Features

* or-2792 default values for subtype are now empty strings ([eca5bdf](https://github.com/informatievlaanderen/association-registry/commit/eca5bdf9f4b9cc5db26a814d1080fe8c885e602c))

## [8.232.1](https://github.com/informatievlaanderen/association-registry/compare/v8.232.0...v8.232.1) (2025-04-23)


### Bug Fixes

* or-2801 change postal code of uitzonderingen ([bf04e10](https://github.com/informatievlaanderen/association-registry/commit/bf04e1043a99dd36714aaab9fd40daa9dcad91ff))

# [8.232.0](https://github.com/informatievlaanderen/association-registry/compare/v8.231.0...v8.232.0) (2025-04-22)


### Bug Fixes

* or-2727 fix verschillende locaties in publiek zoeken ([4e052d7](https://github.com/informatievlaanderen/association-registry/commit/4e052d7eff2d238efb229e50fae240769ac10fab))
* or-2727 implement idempotency check to fix different locations in beheer zoeken ([f04aa5a](https://github.com/informatievlaanderen/association-registry/commit/f04aa5aabc221298b4f82df023da5abcd804d543))


### Features

* or-2801 corrigeer werkingsgebieden voor bepaalde uitzonderingen ([c89a05e](https://github.com/informatievlaanderen/association-registry/commit/c89a05ec1e1ad0a3567dd817ad3f769e809dd7c3))

# [8.231.0](https://github.com/informatievlaanderen/association-registry/compare/v8.230.6...v8.231.0) (2025-04-17)


### Features

* set scrape interval for otel to 15s ([65cf6a1](https://github.com/informatievlaanderen/association-registry/commit/65cf6a1211f25eb9f201aa1fdabf6b7792122687))

## [8.230.6](https://github.com/informatievlaanderen/association-registry/compare/v8.230.5...v8.230.6) (2025-04-17)


### Bug Fixes

* build elastic on public projections ([01f623f](https://github.com/informatievlaanderen/association-registry/commit/01f623f274d122d0aacf04a70faa086cf441f43e))

## [8.230.5](https://github.com/informatievlaanderen/association-registry/compare/v8.230.4...v8.230.5) (2025-04-17)


### Bug Fixes

* set pre gen marten true for acm ([ca65e01](https://github.com/informatievlaanderen/association-registry/commit/ca65e0173957f715225022df0173ce1d02e6b3cc))

## [8.230.4](https://github.com/informatievlaanderen/association-registry/compare/v8.230.3...v8.230.4) (2025-04-16)


### Bug Fixes

* regen marten on build public projections ([34d0035](https://github.com/informatievlaanderen/association-registry/commit/34d00356e20973bfdd87418afa8d29ad965ebe27))

## [8.230.3](https://github.com/informatievlaanderen/association-registry/compare/v8.230.2...v8.230.3) (2025-04-16)


### Bug Fixes

* or-2799 add a delay for fetching nuts and lau info ([fba6b40](https://github.com/informatievlaanderen/association-registry/commit/fba6b40b20c53fb24a74e24553a830100fbe0196))

## [8.230.2](https://github.com/informatievlaanderen/association-registry/compare/v8.230.1...v8.230.2) (2025-04-16)


### Bug Fixes

* or-2799 add logging for retrieving postal info from grar ([f3ac83e](https://github.com/informatievlaanderen/association-registry/commit/f3ac83e622222f21f99700656959334f6cad31b3))

## [8.230.1](https://github.com/informatievlaanderen/association-registry/compare/v8.230.0...v8.230.1) (2025-04-15)


### Bug Fixes

* depend on unit tests from release ([d6b4042](https://github.com/informatievlaanderen/association-registry/commit/d6b4042ed261aad98aa285ca9f99a2dbad748e8d))
* enable a few more services for domain tests ([e7b1e16](https://github.com/informatievlaanderen/association-registry/commit/e7b1e16df91bd401372b2c9e70593c90ae5e7366))
* more naming fixes; force build ([ee16103](https://github.com/informatievlaanderen/association-registry/commit/ee16103fd877020c7e50d296fbd020c127a2a54f))

# [8.230.0](https://github.com/informatievlaanderen/association-registry/compare/v8.229.1...v8.230.0) (2025-04-10)


### Features

* or-2775 add link to public confluence on swagger docs ([9a47064](https://github.com/informatievlaanderen/association-registry/commit/9a47064884511b89ba386484cadabf29d0737db1))

## [8.229.1](https://github.com/informatievlaanderen/association-registry/compare/v8.229.0...v8.229.1) (2025-04-10)


### Bug Fixes

* or-2711 use cancelationtoken.none for retrieving nuts lau info ([5236941](https://github.com/informatievlaanderen/association-registry/commit/5236941a5815db6db0e207f94552f2c9f11e2115))

# [8.229.0](https://github.com/informatievlaanderen/association-registry/compare/v8.228.0...v8.229.0) (2025-04-10)


### Bug Fixes

* or-2711 add nvt to list of available werkingsgebieden ([4889de1](https://github.com/informatievlaanderen/association-registry/commit/4889de1a4453c438b0e722c997b5cb4813b56a63))
* or-2788 add 200 responses to swagger docs ([99ebedf](https://github.com/informatievlaanderen/association-registry/commit/99ebedfa06fd1b90f6902af3a2b9536962654db1))


### Features

* or-2711 allow also postalcodes from brussel when fetching nuts and lau info ([41109b3](https://github.com/informatievlaanderen/association-registry/commit/41109b36b131fe4f03919d04f32005c9e8b11638))
* or-2711 expand grarclient to fetch nuts and lau information ([df32bb8](https://github.com/informatievlaanderen/association-registry/commit/df32bb8377d6b4708fcab98c785ad775e104678a))
* or-2711 fetch all postcodes from grar ([f6155d7](https://github.com/informatievlaanderen/association-registry/commit/f6155d7ea9821e0806bef7b4d214859bef366661))
* or-2711 fetch list of postal codes from grar ([cb52710](https://github.com/informatievlaanderen/association-registry/commit/cb527103adab4c14f1f894b20ce22caa0105a1de))
* or-2711 implement endpoint to sync nuts and lau info ([db26859](https://github.com/informatievlaanderen/association-registry/commit/db26859f389d20f9e362cbd205e01ca601146d8d))
* or-2711 implement Nuts lau from grar fetcher ([bfec460](https://github.com/informatievlaanderen/association-registry/commit/bfec460d9979d9b8b1dab4c761e5726fbef76e74))
* or-2711 modify getting a list of available werkingsgebieden ([c8ed13b](https://github.com/informatievlaanderen/association-registry/commit/c8ed13b3dced73ce7364f1c1ab895587580a34dd))
* or-2711 move services to domain and register them ([2ce9a6e](https://github.com/informatievlaanderen/association-registry/commit/2ce9a6e65d756e5839ee5879699947a48d1addfd))
* or-2711 remove old nuts lau info on sync ([9e10321](https://github.com/informatievlaanderen/association-registry/commit/9e1032163f0b38fe50af568eefd3ab3ce0a1b148))

# [8.228.0](https://github.com/informatievlaanderen/association-registry/compare/v8.227.1...v8.228.0) (2025-04-07)


### Features

* or-2731 add documentation for expected sequences and etag in swagger ([ea69da2](https://github.com/informatievlaanderen/association-registry/commit/ea69da2300abc7e6d87cd7596e24bff48c00a99c))

## [8.227.1](https://github.com/informatievlaanderen/association-registry/compare/v8.227.0...v8.227.1) (2025-04-04)


### Bug Fixes

* or-2776 throw exception when duplicate elastic response is not valid ([64981b9](https://github.com/informatievlaanderen/association-registry/commit/64981b90a239bfeb62f0275e58f1894ea50b9aa8))

# [8.227.0](https://github.com/informatievlaanderen/association-registry/compare/v8.226.0...v8.227.0) (2025-04-04)


### Features

* or-2778 catch, log, throw kbo sync lambda exceptions ([027ae08](https://github.com/informatievlaanderen/association-registry/commit/027ae0881f6c7133145bf95a47e509073c4f9190))

# [8.226.0](https://github.com/informatievlaanderen/association-registry/compare/v8.225.2...v8.226.0) (2025-04-03)


### Features

* or-2778 add org scope id directly from env vars ([068843b](https://github.com/informatievlaanderen/association-registry/commit/068843b378a99fe806074942caf8f929a1decdd7))

## [8.225.2](https://github.com/informatievlaanderen/association-registry/compare/v8.225.1...v8.225.2) (2025-04-03)


### Bug Fixes

* or-2653 add assembly version to swagger json ([6d87591](https://github.com/informatievlaanderen/association-registry/commit/6d875917b4ec633ff0d15edd0b122240b29b24d6))
* or-2653 add constant for open api extensions ([e95a309](https://github.com/informatievlaanderen/association-registry/commit/e95a30930cab86452d6d3fe034a22ec5fd702466))

## [8.225.1](https://github.com/informatievlaanderen/association-registry/compare/v8.225.0...v8.225.1) (2025-04-03)


### Bug Fixes

* or-2778 rename build-arg for git hash in swagger ([00973e5](https://github.com/informatievlaanderen/association-registry/commit/00973e5633cbceb581d12e9519b03d9fd3b95067))

# [8.225.0](https://github.com/informatievlaanderen/association-registry/compare/v8.224.0...v8.225.0) (2025-04-03)


### Features

* or-2778 add org scope id for grafana auth ([df56aa6](https://github.com/informatievlaanderen/association-registry/commit/df56aa65c009ebcde156b5be953ed43befb2508b))

# [8.224.0](https://github.com/informatievlaanderen/association-registry/compare/v8.223.1...v8.224.0) (2025-04-02)


### Bug Fixes

* or-2680 change order of syncing with magda ([f0884be](https://github.com/informatievlaanderen/association-registry/commit/f0884be6c493183c0d7215d3d1e35626f851a1c8))
* or-2680 dont throw error when vereniging is not known for kbo sync ([b983f6c](https://github.com/informatievlaanderen/association-registry/commit/b983f6cbf45640b6cc3df84b93fd3cba2bc0a03a))


### Features

* or-2778 unify log levels ([817116d](https://github.com/informatievlaanderen/association-registry/commit/817116ddb267e805a9a03e90ce3f41fcef31c8b1))

## [8.223.1](https://github.com/informatievlaanderen/association-registry/compare/v8.223.0...v8.223.1) (2025-03-27)


### Bug Fixes

* or-2748 use superAdminClient for local docker; restart services on failure ([94caa2d](https://github.com/informatievlaanderen/association-registry/commit/94caa2d9af85daba0883d185f25d12e5521a72b4))

# [8.223.0](https://github.com/informatievlaanderen/association-registry/compare/v8.222.0...v8.223.0) (2025-03-27)


### Bug Fixes

* or-2672 set subverenigingVan to default when changing from subtype subvereniging ([9d1026d](https://github.com/informatievlaanderen/association-registry/commit/9d1026d16de3b6cbd3cc1b29abe1098806f1cd9d))


### Features

* or-2675 pass git hash ([1cc4764](https://github.com/informatievlaanderen/association-registry/commit/1cc4764019a9d1f1d47d52b8a582417717d51b0b))

# [8.222.0](https://github.com/informatievlaanderen/association-registry/compare/v8.221.0...v8.222.0) (2025-03-25)


### Features

* or-2675 set solution info ([fdbe196](https://github.com/informatievlaanderen/association-registry/commit/fdbe19679eb42436a3201d35524f902a8ec53b5c))

# [8.221.0](https://github.com/informatievlaanderen/association-registry/compare/v8.220.0...v8.221.0) (2025-03-25)


### Bug Fixes

* or-2672 fix error message when adding lidmaatschap and already subvereniging van ([0482839](https://github.com/informatievlaanderen/association-registry/commit/0482839c5d8dfd8e382e6c84b3313c2e107a4b71))
* or-2748 make authentication work for docker built services ([#1094](https://github.com/informatievlaanderen/association-registry/issues/1094)) ([488aa29](https://github.com/informatievlaanderen/association-registry/commit/488aa29bd21e8e48f58f63d83301ee6d5ed7059a))


### Features

* or-2675 don't use build-image.yml for admin projections ([9386b30](https://github.com/informatievlaanderen/association-registry/commit/9386b30fd7ce2f3b59d6e707dd8310e0ee49e61d))
* or-2675 use correct image name ([770ca20](https://github.com/informatievlaanderen/association-registry/commit/770ca2030526a39fdf06ddd6a01af4aaf7bf5b2e))

# [8.220.0](https://github.com/informatievlaanderen/association-registry/compare/v8.219.2...v8.220.0) (2025-03-25)


### Bug Fixes

* or-2675 remove feitelijke vereniging from documentation acm ([1ea59c2](https://github.com/informatievlaanderen/association-registry/commit/1ea59c2785eee4b9a818f25c81df84adcaafaa7c))


### Features

* or-2675 improve documentation around use of versions ([ed23281](https://github.com/informatievlaanderen/association-registry/commit/ed23281192baae8720cbeead314a5675257ba1f7))
* or-2675 improve documentation around use of versions for public api ([c7eaa47](https://github.com/informatievlaanderen/association-registry/commit/c7eaa47b9240a2e1fc44aba03931954303b5e934))

## [8.219.2](https://github.com/informatievlaanderen/association-registry/compare/v8.219.1...v8.219.2) (2025-03-24)


### Bug Fixes

* or-2672 clarify vereniging loaded exception to mention andere vereniging ([3e6b0c6](https://github.com/informatievlaanderen/association-registry/commit/3e6b0c64e240fb6ef1d702ddbdf409caf29da327))
* or-2762 fix NullReferenceException when verifying lidmaatschap already a subvereniging ([37b023e](https://github.com/informatievlaanderen/association-registry/commit/37b023eb0f36d665cc588d387ae95bfa7a4cc21c))

## [8.219.1](https://github.com/informatievlaanderen/association-registry/compare/v8.219.0...v8.219.1) (2025-03-21)


### Bug Fixes

* or-2672 set nullvalues to empty string in powerbi ([e8be895](https://github.com/informatievlaanderen/association-registry/commit/e8be8952bac3ba9eed2f74133078e1aede81fc77))

# [8.219.0](https://github.com/informatievlaanderen/association-registry/compare/v8.218.1...v8.219.0) (2025-03-21)


### Features

* or-2672 prevent setting subvereniging to an existing lidmaatschap ([5493d77](https://github.com/informatievlaanderen/association-registry/commit/5493d77f86892f105dd0fbc76ef0dd81b86f9d86))
* or-2762 prevent adding lidmaatschap of an already existing subvereniging ([942154d](https://github.com/informatievlaanderen/association-registry/commit/942154d5c08b398bbec265b17c119b757d5ec12f))

## [8.218.1](https://github.com/informatievlaanderen/association-registry/compare/v8.218.0...v8.218.1) (2025-03-20)


### Bug Fixes

* or-2748 force build ([ae60a1f](https://github.com/informatievlaanderen/association-registry/commit/ae60a1f5680f5e7e979c99e197ca53fed2236a4e))

# [8.218.0](https://github.com/informatievlaanderen/association-registry/compare/v8.217.0...v8.218.0) (2025-03-20)


### Bug Fixes

* or-2672 save beschrijving and identificatie subvereniging as empty string instead of null ([cb7403f](https://github.com/informatievlaanderen/association-registry/commit/cb7403fcdace6dc62a8131b597b7fe4335a72eef))
* or-2748 don't pass secrets ([1665277](https://github.com/informatievlaanderen/association-registry/commit/1665277205162e410253ad219d88186ad71d117c))
* or-2748 don't use inputs ([47c2214](https://github.com/informatievlaanderen/association-registry/commit/47c2214143cc5e9302b39907b0c646220be7bd0c))
* or-2748 run on ubuntu, don't use image ([2c8ccf8](https://github.com/informatievlaanderen/association-registry/commit/2c8ccf876efc33c63dff1cb2a88ad321da92142d))


### Features

* or-2674 ensure at least one field is given for wijzigen subvereniging ([e787017](https://github.com/informatievlaanderen/association-registry/commit/e787017389fa895df56840b8fb0f00d9a953cc09))
* or-2748 build admin api using docker, allow local build ([c0f7377](https://github.com/informatievlaanderen/association-registry/commit/c0f73779ee7d5ed932c611c647c26e5caff31888))
* or-2757 implement validaties for verfijn naar subvereniging ([24ec63f](https://github.com/informatievlaanderen/association-registry/commit/24ec63f05dbeaf4b148607b325d28f55b7259c09))

# [8.217.0](https://github.com/informatievlaanderen/association-registry/compare/v8.216.1...v8.217.0) (2025-03-19)


### Bug Fixes

* or-2749 make sure primitives don't get reset when updating other properties in search docs ([4e343dd](https://github.com/informatievlaanderen/association-registry/commit/4e343dd0038f9f8b7e48f8af0e26a090390a12f2))


### Features

* or-2676 implement subverenigingen for publiek detail all ([d539f96](https://github.com/informatievlaanderen/association-registry/commit/d539f960e08cf7eef6bcdfe53319b0e332c29e12))
* or-2756 implement powerbi for subverengingen ([ade0898](https://github.com/informatievlaanderen/association-registry/commit/ade0898e86dfa8e561ced7dbd1ca686211f18ba3))

## [8.216.1](https://github.com/informatievlaanderen/association-registry/compare/v8.216.0...v8.216.1) (2025-03-18)


### Bug Fixes

* or-2693 only use 100 percent score for AdresWerdOvergenomenUitAdressenregister ([86e8566](https://github.com/informatievlaanderen/association-registry/commit/86e856683a0d24b0cb0e38d302f062da51ebc1fa))

# [8.216.0](https://github.com/informatievlaanderen/association-registry/compare/v8.215.0...v8.216.0) (2025-03-17)


### Features

* or-2672 choose other wording for id and beschrijving subvereniging ([71bcfa2](https://github.com/informatievlaanderen/association-registry/commit/71bcfa2efc44e07609a06cc21dd236b25ecf4cc1))
* or-2672 clarify AndereVerening property in docs ([c19b500](https://github.com/informatievlaanderen/association-registry/commit/c19b500d99cdc82599d228f086c8c461c1d77ff1))
* or-2672 correct casing in subvereningVan properties in adm/pub api ([e524352](https://github.com/informatievlaanderen/association-registry/commit/e52435224bec1e516eb23a3585e96e60f0a3e20a))

# [8.215.0](https://github.com/informatievlaanderen/association-registry/compare/v8.214.0...v8.215.0) (2025-03-13)


### Bug Fixes

* or-2674 move get name from andere vereniging to commandhandler ([f892688](https://github.com/informatievlaanderen/association-registry/commit/f8926880f7e5ce378ea5321b40aa01da4b944af4))


### Features

* or-2671 implement request validation for verfijn subtype naar feitelijke vereniging ([e317244](https://github.com/informatievlaanderen/association-registry/commit/e3172447cde3d4e5c591689425602b4cc18ff565))
* or-2672 implement all projections for verfijn naar Subvereniging ([4a11584](https://github.com/informatievlaanderen/association-registry/commit/4a115847ca025b8e70d9ce29f2a99df0a82a0ea6))
* or-2672 implement VerenigingssubtypeWerdVerfijndNaarSubvereniging for beheer detail ([e21d9f2](https://github.com/informatievlaanderen/association-registry/commit/e21d9f2f5eeb4a020d29bfaa572c8b49a5a015c3))
* or-2672 implement VerenigingssubtypeWerdVerfijndNaarSubvereniging in duplicate detection ([693c8cf](https://github.com/informatievlaanderen/association-registry/commit/693c8cf58f5df13f43a71306d5c09f242160bc97))
* or-2672 implement verfijn subtype naar subvereniging ([ee08e08](https://github.com/informatievlaanderen/association-registry/commit/ee08e0853dfdb8bca233b85983f730bdb2b51d7c))
* or-2672 set up e2e test for verfijn naar sub ([eecddf9](https://github.com/informatievlaanderen/association-registry/commit/eecddf9523bd15de66b6b704154d5283c48a29b0))
* or-2673 clear SubverenigingVan in projections when changing subtype to nb or fv ([57c0bf9](https://github.com/informatievlaanderen/association-registry/commit/57c0bf9d827ece6be93241b6c687ae41cfcfe3ef))
* or-2674 implement wijzig subtype for beheer historiek ([c6c2e7b](https://github.com/informatievlaanderen/association-registry/commit/c6c2e7babcf569014fde85fe9e8324569ed3f63d))
* or-2674 implement wijzig subtype for beheer zoeken ([48b5d73](https://github.com/informatievlaanderen/association-registry/commit/48b5d73151ccd249aaf1057de06821a1723053b6))
* or-2674 implement wijzig subtype in publiek detail ([17a1318](https://github.com/informatievlaanderen/association-registry/commit/17a1318f652f13ddfecf8c0b6ee7ecb8f8542274))
* or-2674 implement wijzig subtype in publiek zoeken ([5df71ae](https://github.com/informatievlaanderen/association-registry/commit/5df71aee9029cb5bcb8316386e2386cd188d017d))
* or-2674 implement wijzigen sub voor beheer detail ([922610e](https://github.com/informatievlaanderen/association-registry/commit/922610ee599d65c559b53d82c3c1eb7d1d0e209e))

# [8.214.0](https://github.com/informatievlaanderen/association-registry/compare/v8.213.5...v8.214.0) (2025-03-12)


### Bug Fixes

* or-2671 correct reponse texts for wijzigSubtype ([e4032ce](https://github.com/informatievlaanderen/association-registry/commit/e4032cec4eec269adb2f91285390ae896bfa490f))
* or-2671 remove location header for changing subtype ([419e454](https://github.com/informatievlaanderen/association-registry/commit/419e4541fba7a2045ffb1d55838b436299e267ee))
* or-2671 remove subtype for feitelijke vereniging in admin search example ([d54dba9](https://github.com/informatievlaanderen/association-registry/commit/d54dba9a69a9e12ae6498935cc8a5e1c3ea8b74d))
* or-2671 remove verenigingstype json ld in beheer detail ([3f980d2](https://github.com/informatievlaanderen/association-registry/commit/3f980d229546b2c3b98a1d8c49b974303aface5c))
* or-2671 set subtype to null for registreer kbo in beheer zoeken ([9edb283](https://github.com/informatievlaanderen/association-registry/commit/9edb283427e5dcfe914a20e4967705bf4a998cc9))
* or-2671 use vzer with subtype for duplicate example ([999c95e](https://github.com/informatievlaanderen/association-registry/commit/999c95ee0dff1432bca37a6604c49e303138737c))


### Features

* or-2671 adapt beheer detail to new subtype/subtypedata split ([cdcc64f](https://github.com/informatievlaanderen/association-registry/commit/cdcc64f9788c7c34e6b5bbfa3504a87830ace5e4))
* or-2671 add more info for changing subtypes ([a26d759](https://github.com/informatievlaanderen/association-registry/commit/a26d7594229070000a8c0d789335d090de6ae9f8))
* or-2671 add possible values for subtype ([7804d21](https://github.com/informatievlaanderen/association-registry/commit/7804d21ea1e5e3d77e18aded80af856f451fd050))
* or-2671 add subtype for acm api ([4b5e513](https://github.com/informatievlaanderen/association-registry/commit/4b5e5131b33dbfce9312710cb6306ec3d0e50650))
* or-2671 add subtype for public detail and search examples ([3abcc9a](https://github.com/informatievlaanderen/association-registry/commit/3abcc9a9fa529232970da75a9a2b9aa9cc4e4d23))
* or-2671 add subtype in admin detail vzer example ([348248a](https://github.com/informatievlaanderen/association-registry/commit/348248a7fe45962fdcbc3fa09b61e77bfc186893))
* or-2671 add subtype in admin search vzer example ([1e02ad9](https://github.com/informatievlaanderen/association-registry/commit/1e02ad92bff13f2c669785d85f89868091e96266))
* or-2671 add swagger docs for wijzig subtype ([f9a8531](https://github.com/informatievlaanderen/association-registry/commit/f9a8531bf2dd35a2e0cced9339c13a1c5e2b04d4))
* or-2671 differentiate between with and without version header in examples ([29443e7](https://github.com/informatievlaanderen/association-registry/commit/29443e781a8a6cd17494cabc7f6dd623a08a8f01))
* or-2671 fix typo in swagger docsÃ ([6b4bdc1](https://github.com/informatievlaanderen/association-registry/commit/6b4bdc17f6eb0e01f67e2a376083a0bedb117caf))
* or-2671 implement nog niet bepaald subtype ([02f0b0d](https://github.com/informatievlaanderen/association-registry/commit/02f0b0d3fbaf4155d3159b3e717fb005feb1a2f2))
* or-2671 implement subtype for migration and registration for public search ([4ecf5f8](https://github.com/informatievlaanderen/association-registry/commit/4ecf5f8c75c61d5fcfdea4dc65fde47e570ae7f0))
* or-2671 implement verenigingssubtype for migration, registration ([0c99f43](https://github.com/informatievlaanderen/association-registry/commit/0c99f438037cfb7888c6933c6e384c8d5a9461e8))
* or-2671 implement VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging for acm ([be58010](https://github.com/informatievlaanderen/association-registry/commit/be580107c4909c1fa40c5f2ff941eabde3b6993a))
* or-2671 implement VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging for public search ([0dd6fb3](https://github.com/informatievlaanderen/association-registry/commit/0dd6fb3d9c5706b19e795531940b003d26b43d52))
* or-2671 implement VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging in duplicate detection" ([c4abc08](https://github.com/informatievlaanderen/association-registry/commit/c4abc081c1de86327353591212d0bb3a74b8e6c6))
* or-2671 implement VerenigingssubtypeWerdVerfijndNaarFeitelijkeVereniging in publiek detail ([80b2aca](https://github.com/informatievlaanderen/association-registry/commit/80b2aca4ed8d5826a8ad2c70aa44b1244c7d1081))
* or-2671 implement verfijn subtype naar feitelijke vereniging ([11da976](https://github.com/informatievlaanderen/association-registry/commit/11da976f6d042eccaed1b626949dd53e3ad1bb7d))
* or-2671 implement verfijn subtype naar feitelijke vereniging in beheer detail ([f88bd59](https://github.com/informatievlaanderen/association-registry/commit/f88bd598739963edbc8e54ad3ec178581d6764f6))
* or-2671 reduce subtype to code and name, implement beheer zoek ([3e31ee8](https://github.com/informatievlaanderen/association-registry/commit/3e31ee8ae3c122b3bf90136f1489ecd35dac0eaf))
* or-2671 rename event properly to VerenigingssubtypeWerd... ([78d3d2b](https://github.com/informatievlaanderen/association-registry/commit/78d3d2bf083a06164ef8d8bcbc2927d681b796d5))
* or-2671 rename event to fullest ([694672b](https://github.com/informatievlaanderen/association-registry/commit/694672b9b3174c5488c25ba0c163c37917acc12d))
* or-2671 rename events, adjust description beheer historiek ([5bb3ef6](https://github.com/informatievlaanderen/association-registry/commit/5bb3ef6fa9ea4eb257f570b15e5c6c4aad141d5c))
* or-2671 rename NogNietBepaald naar NietBepaald ([4845949](https://github.com/informatievlaanderen/association-registry/commit/48459492c05e6ca444404c228aa6fef3aca0cec0))
* or-2671 set nog niet bepaald to subtype for registratie ([ef1c454](https://github.com/informatievlaanderen/association-registry/commit/ef1c454bc3ba083b82c781e8da5e3ea9e8a4fe12))
* or-2671 set subtype for migration and registration events for publiek detail ([6448232](https://github.com/informatievlaanderen/association-registry/commit/644823297d06dcd79ca561c3380d266e467517be))
* or-2671 use naming consistent with type vereniging ([4f4876e](https://github.com/informatievlaanderen/association-registry/commit/4f4876e5fd1b7721a89021659a162b357af246ee))
* or-2671 use subtype in potential duplicate response ([7d0ba4b](https://github.com/informatievlaanderen/association-registry/commit/7d0ba4b5025a3c5621942afcf1b59b92b44f1a65))
* or-2673 implement SubtypeWerdTerugGezetNaarNietBepaald for acm ([0f9d6d8](https://github.com/informatievlaanderen/association-registry/commit/0f9d6d834e453611d48901aaf77438a0788db703))
* or-2673 implement SubtypeWerdTerugGezetNaarNietBepaald for beheer historiek ([3142850](https://github.com/informatievlaanderen/association-registry/commit/3142850ff6dfe613a4937d18969bcbab8e62f499))
* or-2673 implement SubtypeWerdTerugGezetNaarNietBepaald for beheer zoeken ([c793507](https://github.com/informatievlaanderen/association-registry/commit/c793507b166fee12cc68cfaa6b72e87ef91f3730))
* or-2673 implement SubtypeWerdTerugGezetNaarNietBepaald for duplicate detection ([de36794](https://github.com/informatievlaanderen/association-registry/commit/de3679498d5f5f65c6267b12a507cedddf92c7ec))
* or-2673 implement SubtypeWerdTerugGezetNaarNietBepaald for publiek detail ([dcdf564](https://github.com/informatievlaanderen/association-registry/commit/dcdf5647ad591cd715f294c14ea57c71bfd67502))
* or-2673 implement SubtypeWerdTerugGezetNaarNietBepaald for publiek zoeken ([30e4973](https://github.com/informatievlaanderen/association-registry/commit/30e49737598f71c33fa560c8ecbdd2c893cb0744))
* or-2673 implement zet subtype terug naar nog niet bepaald in beheer detail ([36ab5e0](https://github.com/informatievlaanderen/association-registry/commit/36ab5e0856a590acfb3fe333f2806ac37f015851))


### Reverts

* Revert "feat: or-2671 rename event to fullest" ([facd720](https://github.com/informatievlaanderen/association-registry/commit/facd720488ab10f0f17bf0a13e164c55dcc2f4a0))

## [8.213.5](https://github.com/informatievlaanderen/association-registry/compare/v8.213.4...v8.213.5) (2025-03-05)

## [8.213.4](https://github.com/informatievlaanderen/association-registry/compare/v8.213.3...v8.213.4) (2025-03-05)


### Bug Fixes

* or-2670 handle migration for deleted verenigingen in insz projection ([e63a465](https://github.com/informatievlaanderen/association-registry/commit/e63a46513bb004d2b63b04b316f44dd7244d2310))
* use right folder naming ([c633cac](https://github.com/informatievlaanderen/association-registry/commit/c633cace3c9625ae37b27292787ba74df32eda08))

## [8.213.3](https://github.com/informatievlaanderen/association-registry/compare/v8.213.2...v8.213.3) (2025-02-27)


### Bug Fixes

* or-2669 return fv when registreer fv for duplicate detection ([4083a53](https://github.com/informatievlaanderen/association-registry/commit/4083a53f8db3e937f39ba94641fcca12ac151750))

## [8.213.2](https://github.com/informatievlaanderen/association-registry/compare/v8.213.1...v8.213.2) (2025-02-27)


### Bug Fixes

* or-2670 use append optimistic to fix version behavior for migrating to vzer ([ee126a3](https://github.com/informatievlaanderen/association-registry/commit/ee126a3f54a6006e456a7b0eda4ab07885f65700))

## [8.213.1](https://github.com/informatievlaanderen/association-registry/compare/v8.213.0...v8.213.1) (2025-02-26)


### Bug Fixes

* or-2670 set header for migrate to vzer event ([299e9c3](https://github.com/informatievlaanderen/association-registry/commit/299e9c3a340c185cb1e6330f6431a651190d4766))

# [8.213.0](https://github.com/informatievlaanderen/association-registry/compare/v8.212.0...v8.213.0) (2025-02-26)


### Bug Fixes

* or-2721 implement missing events to powerbi projections ([d56c38f](https://github.com/informatievlaanderen/association-registry/commit/d56c38f46848d75cc81305b0d724255375ae0bd3))


### Features

* implement vzer migratie service ([9eed835](https://github.com/informatievlaanderen/association-registry/commit/9eed8351307cb3efe66e269093d568b2ce12d90d))
* or-2670 implement vzer migratie for acm ([407eada](https://github.com/informatievlaanderen/association-registry/commit/407eada43802c386620ad194fdbc4f259c840106))
* or-2670 implement vzer migratie for beheer detail ([f933714](https://github.com/informatievlaanderen/association-registry/commit/f93371452aaddc243db0b04c30ae9ab6ccb6a718))
* or-2670 implement vzer migratie for beheer historiek ([83278c4](https://github.com/informatievlaanderen/association-registry/commit/83278c4fb408068f25c28749714c6190106b2208))
* or-2670 implement vzer migratie for beheer zoeken ([9950096](https://github.com/informatievlaanderen/association-registry/commit/99500967e0263e4641d9466a692297cb676c6996))
* or-2670 implement vzer migratie for publiek detail ([eeb7861](https://github.com/informatievlaanderen/association-registry/commit/eeb7861495872b417b7d82fd4036dc490f635e11))
* or-2670 implement vzer migratie for publiek zoeken ([940df67](https://github.com/informatievlaanderen/association-registry/commit/940df67af88a838213cdfa6d09c78d4927afada2))

# [8.212.0](https://github.com/informatievlaanderen/association-registry/compare/v8.211.2...v8.212.0) (2025-02-24)


### Features

* or-2669 add vzers to duplicate detections, add vzer to all vereniging types ([ccd8b1c](https://github.com/informatievlaanderen/association-registry/commit/ccd8b1c73130a77c755deaefaee10d128c9802e3))
* or-2669 handle vzer registration in sequence projection ([ab71a5c](https://github.com/informatievlaanderen/association-registry/commit/ab71a5c48c39a961a69fb1a54b54d3c9470fce15))
* or-2669 handle vzer was registered for admin detail ([1992d97](https://github.com/informatievlaanderen/association-registry/commit/1992d977058da1ecc7680f848a6071ec3dbf0515))
* or-2669 implement acm for registreer vzer ([c090332](https://github.com/informatievlaanderen/association-registry/commit/c09033257d3fc729591599a89e176b3ad2a7dd59))
* or-2669 implement beheer historiek for vzer ([6683cd9](https://github.com/informatievlaanderen/association-registry/commit/6683cd9e9d42f85ee76b2b2bd5e29190df454624))
* or-2669 implement beheer zoeken for registreer vzer ([051d7d0](https://github.com/informatievlaanderen/association-registry/commit/051d7d09276493ac0b42559ec32cb1707121345f))
* or-2669 implement publiek detail for registreer vzer ([767a4cb](https://github.com/informatievlaanderen/association-registry/commit/767a4cbe241d5950b2352a1fddc04536eaabcc21))
* or-2669 implement publiek zoeken for registreer vzer ([7614654](https://github.com/informatievlaanderen/association-registry/commit/76146545d4551ae67954929fa5a1df0a188bb71e))
* or-2669 implement registration endpoint for vzer ([573381f](https://github.com/informatievlaanderen/association-registry/commit/573381f5fccd73da2d4b4181b9e38e085936c4a3))
* or-2669 registreer vzer instead of fv when registreer fv or vzer ([83b7411](https://github.com/informatievlaanderen/association-registry/commit/83b7411f343f93764bc0f1d64ec6f99adc5c9ba1))

## [8.211.2](https://github.com/informatievlaanderen/association-registry/compare/v8.211.1...v8.211.2) (2025-02-24)


### Bug Fixes

* or-2664 fix api docs for v2 vzer ([a463f64](https://github.com/informatievlaanderen/association-registry/commit/a463f6419658c1fa08d903cd9a969389187863aa))

## [8.211.1](https://github.com/informatievlaanderen/association-registry/compare/v8.211.0...v8.211.1) (2025-02-20)

# [8.211.0](https://github.com/informatievlaanderen/association-registry/compare/v8.210.0...v8.211.0) (2025-02-19)


### Features

* or-2667 add swagger docs for v2 ([7127ed4](https://github.com/informatievlaanderen/association-registry/commit/7127ed427f5614e7a519b55ff8bdea7b0055aa4a))

# [8.210.0](https://github.com/informatievlaanderen/association-registry/compare/v8.209.5...v8.210.0) (2025-02-19)


### Features

* or-2685 add override minimumscore endpoint ([b23b297](https://github.com/informatievlaanderen/association-registry/commit/b23b29781a6b2c428836db38b71a98e4bfeb0d1a))

## [8.209.5](https://github.com/informatievlaanderen/association-registry/compare/v8.209.4...v8.209.5) (2025-02-19)


### Bug Fixes

* or-2689 don't count dubbels when calculating facets ([cd95318](https://github.com/informatievlaanderen/association-registry/commit/cd95318f1efd7cd9c90be97a9afaf1f80c997a2e))

## [8.209.4](https://github.com/informatievlaanderen/association-registry/compare/v8.209.3...v8.209.4) (2025-02-18)


### Bug Fixes

* or-2678 return corresponderende vcodes when adding vertegenwoordiger in acm ([6195536](https://github.com/informatievlaanderen/association-registry/commit/619553692aee05cc185e429cd363fde0d2c68377))

## [8.209.3](https://github.com/informatievlaanderen/association-registry/compare/v8.209.2...v8.209.3) (2025-02-18)


### Bug Fixes

* or-2685 use IRevisioned to force numeric revisions ([a493f7e](https://github.com/informatievlaanderen/association-registry/commit/a493f7ec01d672a1b88c1c848c0829602e212c5d))

## [8.209.2](https://github.com/informatievlaanderen/association-registry/compare/v8.209.1...v8.209.2) (2025-02-18)


### Bug Fixes

* or-2685 delete sequence document view on rebuild ([548d247](https://github.com/informatievlaanderen/association-registry/commit/548d24732f85f9b36262de1745ef188bbe28f715))

## [8.209.1](https://github.com/informatievlaanderen/association-registry/compare/v8.209.0...v8.209.1) (2025-02-18)


### Bug Fixes

* or-2685 set numeric revision policy for PubliekVerenigingSequenceDocument ([a39479f](https://github.com/informatievlaanderen/association-registry/commit/a39479f95fb42efd7a44d35f39d6868af41c4591))

# [8.209.0](https://github.com/informatievlaanderen/association-registry/compare/v8.208.0...v8.209.0) (2025-02-17)


### Features

* or-2665 modify search query to search on vzer and fv when searching for verenigingstype ([55d7c8b](https://github.com/informatievlaanderen/association-registry/commit/55d7c8bf4688ee55bed0a93f2b815cf433331738))

# [8.208.0](https://github.com/informatievlaanderen/association-registry/compare/v8.207.2...v8.208.0) (2025-02-13)


### Bug Fixes

* or-2665 add first e2e test ([1815dd7](https://github.com/informatievlaanderen/association-registry/commit/1815dd76c73534139861d4c162633bb20646dde1))
* or-2665 store an init event so all projections get started (hack) ([72d3e20](https://github.com/informatievlaanderen/association-registry/commit/72d3e20b8793641784df70e7261a03ac7d5b6894))
* or-2665 update marten, add healtchecks, move version header ([cc83411](https://github.com/informatievlaanderen/association-registry/commit/cc83411172cb1b70e9db20e1583e13c707797593))
* or-2665 use expectedSequence to make sure projections are ready ([5ae20cc](https://github.com/informatievlaanderen/association-registry/commit/5ae20cc6dd4d31ee9f9675bf5cac26eb9391829a))


### Features

* or-2665 return vzer for beheer detail when using v2 api ([80b28c2](https://github.com/informatievlaanderen/association-registry/commit/80b28c23178093ab95c1c8fbcc68ad33e5a76405))
* or-2665 return vzer in beheer zoek for api version v2Ã ([d828db1](https://github.com/informatievlaanderen/association-registry/commit/d828db1d26f68c538a5b1908ac4564d45514543c))
* or-2665 return vzer in publiek detail for api version v2 ([218a104](https://github.com/informatievlaanderen/association-registry/commit/218a1047776b67a4931a3d19281399a70022f534))
* or-2665 return vzer in publiek zoek for api version v2 ([c9d9fa0](https://github.com/informatievlaanderen/association-registry/commit/c9d9fa007aa380d74765b71b24b8d4af4132c938))

## [8.207.2](https://github.com/informatievlaanderen/association-registry/compare/v8.207.1...v8.207.2) (2025-02-07)


### Bug Fixes

* or-2350 dont use fuziness on shingle for duplicate detection ([23e5de6](https://github.com/informatievlaanderen/association-registry/commit/23e5de6d6d0e68aec8f3f452b3fe05af24c6d790))

## [8.207.1](https://github.com/informatievlaanderen/association-registry/compare/v8.207.0...v8.207.1) (2025-02-07)


### Bug Fixes

* or-2350 trim spaces on query for duplication detection ([95a2182](https://github.com/informatievlaanderen/association-registry/commit/95a21825a637f2c24d41a8f57307a0881d8238b0))
* or-2530 remove gemeentenaam from verenigingsnaam on duplicate detection ([a6c51c1](https://github.com/informatievlaanderen/association-registry/commit/a6c51c19accd3db99f2c666d1bc17962039e310e))

# [8.207.0](https://github.com/informatievlaanderen/association-registry/compare/v8.206.4...v8.207.0) (2025-02-06)


### Bug Fixes

* or-2350 use 67 percent in matching on naam and remove naam.full ([a00e2ca](https://github.com/informatievlaanderen/association-registry/commit/a00e2ca8945e0fbad60939dae5a4d3dd2050dd79))


### Features

* or-2350 use 67 percent and filter municipality from naam query in duplication detection ([d392876](https://github.com/informatievlaanderen/association-registry/commit/d3928764885bb8ea4e0cc7b1494dfe01d9e0c7e5))

## [8.206.4](https://github.com/informatievlaanderen/association-registry/compare/v8.206.3...v8.206.4) (2025-02-06)


### Bug Fixes

* or-2350 dont use stopwords on gemeente for duplicate detection ([e682039](https://github.com/informatievlaanderen/association-registry/commit/e6820391bb828fbc53fc37ec7c055634c52ba648))

## [8.206.3](https://github.com/informatievlaanderen/association-registry/compare/v8.206.2...v8.206.3) (2025-02-05)


### Bug Fixes

* use generated token for semantic release ([d736e49](https://github.com/informatievlaanderen/association-registry/commit/d736e49500ed2b7023ec2114932a8b6876167642))

## [8.206.2](https://github.com/informatievlaanderen/association-registry/compare/v8.206.1...v8.206.2) (2025-02-05)


### Bug Fixes

* force build ([bf7a2e1](https://github.com/informatievlaanderen/association-registry/commit/bf7a2e1a3b0260a3b025b454fab671019882c1be))

## [8.206.1](https://github.com/informatievlaanderen/association-registry/compare/v8.206.0...v8.206.1) (2025-02-05)


### Bug Fixes

* or-2350 replace hyphen with spaces and fix municipality filter for duplicate detection ([ecdc541](https://github.com/informatievlaanderen/association-registry/commit/ecdc541d6d23346a716d93e9798fb985360556b4))

# [8.206.0](https://github.com/informatievlaanderen/association-registry/compare/v8.205.2...v8.206.0) (2025-02-04)


### Bug Fixes

* or-2350 use vereniging index for search index instead of duplication index ([43dde2b](https://github.com/informatievlaanderen/association-registry/commit/43dde2bc6122e7a33fe716aa7831e6c7081fd059))


### Features

* or-2350 allow to set minimumscore for duplicate detection from app defs ([b2461e0](https://github.com/informatievlaanderen/association-registry/commit/b2461e0987cd35c0801286602d3c4946d689ce36))
* or-2350 general cleanup on dupe detection ([8b1e1dc](https://github.com/informatievlaanderen/association-registry/commit/8b1e1dc2f1bd0be7aa9f757b99a05461a73453b0))
* or-2350 improve dubbeldetectie ([8e03add](https://github.com/informatievlaanderen/association-registry/commit/8e03add430071d4bf27b93d59066f8154445b97c))
* or-2350 improve duplicate detection ([462e830](https://github.com/informatievlaanderen/association-registry/commit/462e830e98c142b83282e5572aee300fa407c05a))
* or-2350 try muni's as stopwords ([f87100c](https://github.com/informatievlaanderen/association-registry/commit/f87100ca2488f989bb69f4c965aa9801b6727110))
* or-2350 use params in dupe detection ([6d47210](https://github.com/informatievlaanderen/association-registry/commit/6d47210edfc478d12ce9fe4908458582a2b381c4))
* trial with fingerprinting ([c9ccd63](https://github.com/informatievlaanderen/association-registry/commit/c9ccd63b00d2cb066655a29b4012cf0bcc44a944))
* trial with less queries ([82abb0a](https://github.com/informatievlaanderen/association-registry/commit/82abb0a5c3da3529dc3b31d962e437c17e213631))

## [8.205.2](https://github.com/informatievlaanderen/association-registry/compare/v8.205.1...v8.205.2) (2025-01-30)


### Bug Fixes

* or-2186 only sync status when vereniging werd gestopt in kbo ([4133c83](https://github.com/informatievlaanderen/association-registry/commit/4133c83d73cfd8ddf2f426b824f54511b69fd051))
* or-2462 only use necessary data in kbo sync for stopped vereniging ([0b984ce](https://github.com/informatievlaanderen/association-registry/commit/0b984cecb1a882b2d1b3439d757cec9ebfa43c20))

## [8.205.1](https://github.com/informatievlaanderen/association-registry/compare/v8.205.0...v8.205.1) (2025-01-27)


### Bug Fixes

* or-2583 roll back to before telemetry ([2e15cfe](https://github.com/informatievlaanderen/association-registry/commit/2e15cfe71b33848d54e0b60cd441adcdab915026))

# [8.205.0](https://github.com/informatievlaanderen/association-registry/compare/v8.204.1...v8.205.0) (2025-01-27)


### Bug Fixes

* or-2583 remove unused ref ([62a943a](https://github.com/informatievlaanderen/association-registry/commit/62a943a5a88c60814458bdc36e1a0b44013f74b6))


### Features

* or-2583 use configuration object ([36538d9](https://github.com/informatievlaanderen/association-registry/commit/36538d9a976df4c856762e63671c1d271b281bc4))

## [8.204.1](https://github.com/informatievlaanderen/association-registry/compare/v8.204.0...v8.204.1) (2025-01-24)


### Bug Fixes

* or-2583 fix npe ([4612e1c](https://github.com/informatievlaanderen/association-registry/commit/4612e1c301ca665dd98d38c63d8d0da0834edafb))

# [8.204.0](https://github.com/informatievlaanderen/association-registry/compare/v8.203.0...v8.204.0) (2025-01-24)


### Features

* or-2583 Add more telemetry ([b31b54e](https://github.com/informatievlaanderen/association-registry/commit/b31b54ed9d0c3333f2a2eefb9a944dbfc7a371f6))

# [8.203.0](https://github.com/informatievlaanderen/association-registry/compare/v8.202.0...v8.203.0) (2025-01-24)


### Features

* or-2583 add logging when magda response could not be serialized ([a4a7ef3](https://github.com/informatievlaanderen/association-registry/commit/a4a7ef34775d86fb2d223b8c2cb213863bb814e1))
* or-2583 add meter and flush ([f659d30](https://github.com/informatievlaanderen/association-registry/commit/f659d303e10c66c6503c790566b99c1016ab6e5b))
* or-2583 Clean up observability ([f1c39da](https://github.com/informatievlaanderen/association-registry/commit/f1c39da105fc8c33f03b88c5cc029e7eb8f6def3))
* or-2583 Set up meter and tracing ([12feb28](https://github.com/informatievlaanderen/association-registry/commit/12feb284174e4b35abbab20d9b954dbad626fa4a))

# [8.202.0](https://github.com/informatievlaanderen/association-registry/compare/v8.201.6...v8.202.0) (2025-01-24)


### Features

* or-2583 add observability for kbo sync lambda ([66b1e8d](https://github.com/informatievlaanderen/association-registry/commit/66b1e8d51baf6852dde9afded16453e99285d9f2))

## [8.201.6](https://github.com/informatievlaanderen/association-registry/compare/v8.201.5...v8.201.6) (2025-01-23)


### Bug Fixes

* or-2583 use AssociationRegistry.Events.IEvent instead of marten.IEvent ([21a48cc](https://github.com/informatievlaanderen/association-registry/commit/21a48cc4c1b879c3499d550fab36a500de989b08))

## [8.201.5](https://github.com/informatievlaanderen/association-registry/compare/v8.201.4...v8.201.5) (2025-01-23)


### Bug Fixes

* or-2583 add eventtypes to sync kbo lambda marten options ([9097c72](https://github.com/informatievlaanderen/association-registry/commit/9097c72cd305ca6ebfb3e0d015c5e611475899e2))

## [8.201.4](https://github.com/informatievlaanderen/association-registry/compare/v8.201.3...v8.201.4) (2025-01-23)


### Bug Fixes

* or-2583 change credentials for upload lambda in github workflow ([32173f9](https://github.com/informatievlaanderen/association-registry/commit/32173f939f5e0bed5da5e6871780c24bdae575e3))

## [8.201.3](https://github.com/informatievlaanderen/association-registry/compare/v8.201.2...v8.201.3) (2025-01-22)


### Bug Fixes

* or-2583 add env for lambda deploy ([ef5bbcc](https://github.com/informatievlaanderen/association-registry/commit/ef5bbcc6f2ad1ba2510367b93c876c852b02f644))

## [8.201.2](https://github.com/informatievlaanderen/association-registry/compare/v8.201.1...v8.201.2) (2025-01-22)


### Bug Fixes

* or-2583 use dedicated user for lambda deploy ([47a660e](https://github.com/informatievlaanderen/association-registry/commit/47a660efe7211065c25b4fc3765e461cc1912430))

## [8.201.1](https://github.com/informatievlaanderen/association-registry/compare/v8.201.0...v8.201.1) (2025-01-22)


### Bug Fixes

* or-2583 change aws configure credentials in main.yml ([77dd505](https://github.com/informatievlaanderen/association-registry/commit/77dd505ede880077f4288afd11acb229ba3c0143))

# [8.201.0](https://github.com/informatievlaanderen/association-registry/compare/v8.200.1...v8.201.0) (2025-01-22)


### Bug Fixes

* or-2583 add amazon.lambda.tools to tools ([768a258](https://github.com/informatievlaanderen/association-registry/commit/768a2583466beb0cbcadc4490f542080ecad497b))
* or-2583 exclude paket.template from referenced projects when publishing ([b1267f0](https://github.com/informatievlaanderen/association-registry/commit/b1267f028821b3a7d00a01eaa267c318f422aec1))
* or-2583 fix missing paket.template ([9825ff1](https://github.com/informatievlaanderen/association-registry/commit/9825ff1cee5b5ea9bea4c5b173a7afe54429f5ef))
* or-2583 really fix missing paket.template ([adc5ac1](https://github.com/informatievlaanderen/association-registry/commit/adc5ac182aca8174012dd63038b0e42f6a5ec55d))
* or-2583 remove AssociationRegistry from paket ([810808d](https://github.com/informatievlaanderen/association-registry/commit/810808d0cb283ccc7d898844cb05db044c970c7a))


### Features

* or-2583 don't publish magda nuget package anymore ([8b03f38](https://github.com/informatievlaanderen/association-registry/commit/8b03f38da2eee7b25f409cf95e093ae797f85c7a))
* or-2583 move kbo sync lambda to association-registry ([29e85ef](https://github.com/informatievlaanderen/association-registry/commit/29e85ef6e1eead32d8b08eb5fa440f6b4c97179d))
* or-2583 restore paket before building ([c0e387d](https://github.com/informatievlaanderen/association-registry/commit/c0e387d1083110ac1f4a349a22c8c2eeba13351b))

## [8.200.1](https://github.com/informatievlaanderen/association-registry/compare/v8.200.0...v8.200.1) (2025-01-21)


### Bug Fixes

* or-2583 include marten cmdline nuget ([cb2d703](https://github.com/informatievlaanderen/association-registry/commit/cb2d70353b4cb9f215873000042bc5f84e138419))

# [8.200.0](https://github.com/informatievlaanderen/association-registry/compare/v8.199.1...v8.200.0) (2025-01-20)


### Bug Fixes

* or-2583 add defaults for kbo sync queue in tests ([a506893](https://github.com/informatievlaanderen/association-registry/commit/a5068938da830ad703f4ecffcd4a386b8ab497fe))
* or-2583 use kbo sync queue name and publish messages to it ([0fbcab6](https://github.com/informatievlaanderen/association-registry/commit/0fbcab67f3e0901cb4b8b12504770c5a450a6ec6))


### Features

* or-2583 publish message in raw json ([c3ec967](https://github.com/informatievlaanderen/association-registry/commit/c3ec9670e9a707d3221533f67ae71538d9e42aa7))

## [8.199.1](https://github.com/informatievlaanderen/association-registry/compare/v8.199.0...v8.199.1) (2025-01-20)


### Bug Fixes

* remove DecentraalBeheer folder from namespace ([3a38b6e](https://github.com/informatievlaanderen/association-registry/commit/3a38b6e76f9a84f541101086e7a977dd4cbb6c34))

# [8.199.0](https://github.com/informatievlaanderen/association-registry/compare/v8.198.0...v8.199.0) (2025-01-16)


### Features

* or-2350 add naam of duplicate vereniging ([e4db7ac](https://github.com/informatievlaanderen/association-registry/commit/e4db7acf1571d780652da8ce58e7a32e1c4e353b))

# [8.198.0](https://github.com/informatievlaanderen/association-registry/compare/v8.197.0...v8.198.0) (2025-01-16)


### Features

* or-2350 fix endpoint for duplicate check ([efe74fc](https://github.com/informatievlaanderen/association-registry/commit/efe74fc02542f3b9246200736944854ba76b5726))

# [8.197.0](https://github.com/informatievlaanderen/association-registry/compare/v8.196.0...v8.197.0) (2025-01-16)


### Features

* or-2350 add admin endpoint to analyze duplicates ([be381d3](https://github.com/informatievlaanderen/association-registry/commit/be381d33a76eb2b26351fa5a5e2b74f3ef549902))

# [8.196.0](https://github.com/informatievlaanderen/association-registry/compare/v8.195.2...v8.196.0) (2025-01-16)


### Features

* or-2654 add dubbel to api docs for beheer detail ([427df58](https://github.com/informatievlaanderen/association-registry/commit/427df58462abb804d74a3d014eb3724d60772c7b))

## [8.195.2](https://github.com/informatievlaanderen/association-registry/compare/v8.195.1...v8.195.2) (2025-01-15)


### Bug Fixes

* or-2638 make sure booleans dont get reset on update elastic docs ([1d8205e](https://github.com/informatievlaanderen/association-registry/commit/1d8205e680843788d9fe2b5406f3f6a6440bd29f))
* or-2638 verwerk weigering dubbel only on domain exceptions, otherwise dlq ([e1070a5](https://github.com/informatievlaanderen/association-registry/commit/e1070a51daa5ec004c4e58e72b27acf89942bcb5))

## [8.195.1](https://github.com/informatievlaanderen/association-registry/compare/v8.195.0...v8.195.1) (2025-01-14)


### Bug Fixes

* or-2593 dont make corresponderendeVCodes empty when applying changes for beheer zoeken ([387dbd4](https://github.com/informatievlaanderen/association-registry/commit/387dbd455ae83da5e9b139d07abf152ce0cfaf64))
* or-2593 dont make hoofdactiviteiten empty when applying changes for duplicate detection ([d5d3ad3](https://github.com/informatievlaanderen/association-registry/commit/d5d3ad3556741b270817fe678e4a162b07d88111))

# [8.195.0](https://github.com/informatievlaanderen/association-registry/compare/v8.194.4...v8.195.0) (2025-01-13)


### Features

* or-1716 implement dubbeldetectie projecties for corrigeer dubbels ([8925285](https://github.com/informatievlaanderen/association-registry/commit/8925285196a2afeee2703b5d2fc86bc8769ac8d9))

## [8.194.4](https://github.com/informatievlaanderen/association-registry/compare/v8.194.3...v8.194.4) (2025-01-10)

## [8.194.3](https://github.com/informatievlaanderen/association-registry/compare/v8.194.2...v8.194.3) (2025-01-09)

## [8.194.2](https://github.com/informatievlaanderen/association-registry/compare/v8.194.1...v8.194.2) (2025-01-08)


### Bug Fixes

* add missing references to paket.template ([fbe21bf](https://github.com/informatievlaanderen/association-registry/commit/fbe21bfe923b8b42365cfc0172f0508355ddab02))

## [8.194.1](https://github.com/informatievlaanderen/association-registry/compare/v8.194.0...v8.194.1) (2025-01-08)

# [8.194.0](https://github.com/informatievlaanderen/association-registry/compare/v8.193.0...v8.194.0) (2025-01-07)


### Bug Fixes

* or-1716 change message names for historiek ([806e3b9](https://github.com/informatievlaanderen/association-registry/commit/806e3b9f4d660ffb6499cdd570a23c1235b44c5d))
* or-1716 register verwerk weigering dubbel queue ([dc39693](https://github.com/informatievlaanderen/association-registry/commit/dc39693dbfc16c15c852f828af57b1cdebf28b92))
* or-1716 use vorigeStatus when processing undo/weigering dubbels commands ([959f339](https://github.com/informatievlaanderen/association-registry/commit/959f339bb15adba5139a90093f4a855695ca2318))
* or-2335 add message handler for VerwerkWeigeringDubbelDoorAuthentiekeVerenigingMessageHandler ([0271ac5](https://github.com/informatievlaanderen/association-registry/commit/0271ac5cdc84450f6080fd487bbdf062a532e5ea))


### Features

* or-1716 allow aanvaarding correctie dubbele vereniging in authentieke vereniging ([62f6e4b](https://github.com/informatievlaanderen/association-registry/commit/62f6e4bcc31a240ed456e757fd6e018aca0bb074))
* or-1716 implement acm for correctie dubbels ([2932e7e](https://github.com/informatievlaanderen/association-registry/commit/2932e7e5e68053641e541688d7b00392a7676631))
* or-1716 implement beheer detail for correctie dubbels ([349326b](https://github.com/informatievlaanderen/association-registry/commit/349326bafb14e847e3a029aee7ad36e7e3d35b78))
* or-1716 implement beheer historiek for correctie dubbels ([137799a](https://github.com/informatievlaanderen/association-registry/commit/137799a1ef7fe15f5719e402d44dca48047d8ece))
* or-1716 implement beheer zoeken for corrigeer dubbel ([03ed5b7](https://github.com/informatievlaanderen/association-registry/commit/03ed5b7cba9ec87c9adb11322931838c0a6cc89a))
* or-1716 implement CorrigeerMarkeringAlsDubbelVanCommandHandler ([7fa6680](https://github.com/informatievlaanderen/association-registry/commit/7fa668032e930dc1fe06a90aacd74652e40f383a))
* or-1716 implement publiek detail for corrigeer dubbels ([9cf758a](https://github.com/informatievlaanderen/association-registry/commit/9cf758a50e3ad8ab30ce55e926bfcfe50d8c4f6f))
* or-1716 implement publiek zoeken for correctie dubbels ([a7b37d3](https://github.com/informatievlaanderen/association-registry/commit/a7b37d3cf433b5d8d553724089fcf210530dce93))
* or-1716 throw application exception when authentieke vereniging is not my authentieke vereniging ([b8f22e4](https://github.com/informatievlaanderen/association-registry/commit/b8f22e4cc7505d84c8bc8791b83c32b61c222a0e))
* or-1716 throw exception when trying to accept correctie for unknown vereniging ([35eb195](https://github.com/informatievlaanderen/association-registry/commit/35eb19578532b68c0bc08515290742561dc4a3a7))

# [8.193.0](https://github.com/informatievlaanderen/association-registry/compare/v8.192.0...v8.193.0) (2024-12-24)


### Bug Fixes

* or-2334 use dedicated property for IsAuthentieke verenging ([5ce5abf](https://github.com/informatievlaanderen/association-registry/commit/5ce5abf9ec477c8a49bf03c97963b2f1b64a4c90))


### Features

* or-2334 handle grar as command instead of messages ([388eec4](https://github.com/informatievlaanderen/association-registry/commit/388eec424ff4c51b4967cea530c360384d18a6c5))

# [8.192.0](https://github.com/informatievlaanderen/association-registry/compare/v8.191.0...v8.192.0) (2024-12-24)


### Features

* or-2334 return dubbele vereniging as teVerwijderen for publiek deteail all ([729fdc6](https://github.com/informatievlaanderen/association-registry/commit/729fdc61d02492f4cec02ef7130a9523e56824af))

# [8.191.0](https://github.com/informatievlaanderen/association-registry/compare/v8.190.0...v8.191.0) (2024-12-24)


### Bug Fixes

* or-2335 move VerwerkWeigeringDubbelDoorAuthentiekeVereniging naar Verenging ([9dc028e](https://github.com/informatievlaanderen/association-registry/commit/9dc028e041676704d8959e07a5df9c571efdfbd9))


### Features

* or-2335 corrigeer markering dubbele vereniging ([1310573](https://github.com/informatievlaanderen/association-registry/commit/1310573da04ff3327829213a15f6f0a5911d107d))
* or-2335 handle edge cases around VerwerkWeigeringDubbelDoorAuthVereniging ([4f937f1](https://github.com/informatievlaanderen/association-registry/commit/4f937f12a849c3d3af82c8376cabf928c495ad21))
* or-2335 implement acm projection for weigering dubbel ([69a9a56](https://github.com/informatievlaanderen/association-registry/commit/69a9a56005fe00500469674b538a4d031ecc3789))
* or-2335 implement beheer zoeken for weigering dubbel ([2cbfb94](https://github.com/informatievlaanderen/association-registry/commit/2cbfb946b48573313341f64e634535b38a8f6655))
* or-2335 implement dubble detection for weigering dubbel ([d18a761](https://github.com/informatievlaanderen/association-registry/commit/d18a7615b9ad58be1c7b8ad77b66f2bf9a1111eb))
* or-2335 implement historiek projection for weigering dubbel ([98efeec](https://github.com/informatievlaanderen/association-registry/commit/98efeecfefb66a3a87078c00cbd15cbc2b7baf0b))
* or-2335 implement publiek detail for weigering dubbel ([a25b971](https://github.com/informatievlaanderen/association-registry/commit/a25b97160898cfb8ad316a4734fe59da834cd9ef))
* or-2335 implement publiek zoeken for weigering dubbel ([465114d](https://github.com/informatievlaanderen/association-registry/commit/465114d42460c6070f068f3cef0293941c2df6ec))
* or-2335 implement retry mechanism for weigering dubbel ([43664bf](https://github.com/informatievlaanderen/association-registry/commit/43664bfdfa6120675efb638c20f721f18e687a04))
* or-2335 implement verwerk weigering dubbel in beheer detail ([3a0e3be](https://github.com/informatievlaanderen/association-registry/commit/3a0e3be77b32e6403bd191f44b7d1d48ae5ec1d3))
* or-2335 keep track of previous verenigingstatus for WeigeringDubbelDoorAuthentiekeVereniging ([8ff1079](https://github.com/informatievlaanderen/association-registry/commit/8ff107960c8b4ffe2d32131f0cb099b85cd3600c))

# [8.190.0](https://github.com/informatievlaanderen/association-registry/compare/v8.189.0...v8.190.0) (2024-12-19)


### Bug Fixes

* or-2334 change exception message ([972b82e](https://github.com/informatievlaanderen/association-registry/commit/972b82e81b41caae146e186b8993bae8d3c91725))
* or-2334 fix english validation messages for dubbles ([32b6b14](https://github.com/informatievlaanderen/association-registry/commit/32b6b14d361453845de0907c908dfef2204dcccb))


### Features

* or-2334 dont allow markeer als dubbel when vereniging is authentieke vereniging ([e0b101a](https://github.com/informatievlaanderen/association-registry/commit/e0b101a5e8c788269cda78f0682d99d50ce4fa8e))

# [8.189.0](https://github.com/informatievlaanderen/association-registry/compare/v8.188.0...v8.189.0) (2024-12-18)


### Bug Fixes

* or-2334 add markeer dubbel controller as superadmin only ([75b2459](https://github.com/informatievlaanderen/association-registry/commit/75b2459452b614f8267027cd2ffecf6f1f27817e))
* or-2334 remove PostgresSqlOptionsSection from acm api ([8a7c8c1](https://github.com/informatievlaanderen/association-registry/commit/8a7c8c11a77ac0d8c31fd13b123c30088ac45383))


### Features

* or-2334 deny VZER to be marked as double ([6137cfa](https://github.com/informatievlaanderen/association-registry/commit/6137cfacb47c350cd0048956931ecf567ef9ffad))
* or-2334 implement markeer als dubbel in acm ([12b1e79](https://github.com/informatievlaanderen/association-registry/commit/12b1e79d1d1dd357f2524edbcdde3e28b5dbec5c))
* or-2334 update corresponderende vCodes when vereniging aanvaardde dubbele vereniging ([145c451](https://github.com/informatievlaanderen/association-registry/commit/145c451c6a79159263563f4a2930dbc03517786d))

# [8.188.0](https://github.com/informatievlaanderen/association-registry/compare/v8.187.2...v8.188.0) (2024-12-18)


### Features

* or-2334 allow loading a dubbele vereniging for adresmatch and adres nightly sync ([67eec01](https://github.com/informatievlaanderen/association-registry/commit/67eec01d4c01e53eeb2b4c1be83b131fbdd4c5d6))
* or-2334 dont allow loading a dubbele verenigingen by default ([baeb600](https://github.com/informatievlaanderen/association-registry/commit/baeb60074394de34b64f599db5596a67bba387fb))
* or-2334 throw when authentieke vereniging does not exists ([d99c725](https://github.com/informatievlaanderen/association-registry/commit/d99c725a860d0b340875456b669de757efaa7030))
* or-2335 load vereniging with dubbels when handling grar consumer commands ([bf68a09](https://github.com/informatievlaanderen/association-registry/commit/bf68a090a01684573b4126d767691028ac4ce932))

## [8.187.2](https://github.com/informatievlaanderen/association-registry/compare/v8.187.1...v8.187.2) (2024-12-16)


### Bug Fixes

* or-2335 define schema name on marten/wolv. integration ([9d4bcf5](https://github.com/informatievlaanderen/association-registry/commit/9d4bcf5c1607faea0a5400874c4792a620a9e38b))

## [8.187.1](https://github.com/informatievlaanderen/association-registry/compare/v8.187.0...v8.187.1) (2024-12-16)


### Bug Fixes

* or-2335 set wolverine schema to public ([43d53c8](https://github.com/informatievlaanderen/association-registry/commit/43d53c851a517b46e011ca390c59ff6c65fb20b3))

# [8.187.0](https://github.com/informatievlaanderen/association-registry/compare/v8.186.0...v8.187.0) (2024-12-13)


### Bug Fixes

* or-2334 allow chaining for must not on zoek query ([a3fd966](https://github.com/informatievlaanderen/association-registry/commit/a3fd9665ecc2276f5acec5047f359e70c702f2cf))
* or-2334 use type instead of anonymous type for historiek ([35326fb](https://github.com/informatievlaanderen/association-registry/commit/35326fb4a5035ab3ca4ec75921945dfbdb12e441))


### Features

* or-2334 add vcode dubbele vereniging to beheer zoeken when VerenigingAanvaarddeDubbeleVereniging ([05852b9](https://github.com/informatievlaanderen/association-registry/commit/05852b9be7941ac89d8db45a480dd537efbb7c31))
* or-2334 dont return dubbele vereniging for publiek zoeken ([42b0616](https://github.com/informatievlaanderen/association-registry/commit/42b0616f7fd435bef0f2ddacd683343583648277))
* or-2334 dont return dubbele vereniging in beheer zoeken ([d472b45](https://github.com/informatievlaanderen/association-registry/commit/d472b454c0fea04d64b0b66f8704933a3296802f))

# [8.186.0](https://github.com/informatievlaanderen/association-registry/compare/v8.185.0...v8.186.0) (2024-12-12)


### Bug Fixes

* or-2334 remove chaining MustNot for beheer zoeken ([e6d3c9c](https://github.com/informatievlaanderen/association-registry/commit/e6d3c9c96a0a4c334b42ece512f3b6adf3a3cb14))


### Features

* or-2334 do not check dubbeldetection for dubbele vereniging ([0a78ae8](https://github.com/informatievlaanderen/association-registry/commit/0a78ae8c556262abd923fb3858264ee47400f4b4))

# [8.185.0](https://github.com/informatievlaanderen/association-registry/compare/v8.184.0...v8.185.0) (2024-12-12)


### Bug Fixes

* or-2334 remove dubbel properties on publiek detail ([5c32325](https://github.com/informatievlaanderen/association-registry/commit/5c32325e66c7c9c8db9103c298e0fa22bef833c5))


### Features

* or-2334 add VerenigingAanvaarddeDubbeleVereniging in beheer historiek ([b1477c9](https://github.com/informatievlaanderen/association-registry/commit/b1477c97977e6c6c8ffef943a3e7a450a2a2c03b))
* or-2334 implement historiek for VerenigingWerdGemarkeerdAlsDubbelVan ([59e8df5](https://github.com/informatievlaanderen/association-registry/commit/59e8df522ba095a811de0c7ecc443acbd61742ea))

# [8.184.0](https://github.com/informatievlaanderen/association-registry/compare/v8.183.1...v8.184.0) (2024-12-11)


### Bug Fixes

* or-2334 also return verenigingen with status dubbel for publiek detail ([436a294](https://github.com/informatievlaanderen/association-registry/commit/436a294a12f477c7b960733489f3d819daca2aa6))
* or-2334 combine empty and null validation ([88793cc](https://github.com/informatievlaanderen/association-registry/commit/88793cc377d48da213122f7443fd1c36200ac4f4))
* or-2334 correct endpoint route and documentation ([815d190](https://github.com/informatievlaanderen/association-registry/commit/815d1905e0a27a71450b8de8de690540842e0942))
* or-2334 fix exception message VerenigingKanGeenDubbelWordenVanVerwijderdeVerenigingÃ ([3e28cfc](https://github.com/informatievlaanderen/association-registry/commit/3e28cfc74794e79661e1171789faaa9c2364f0f6))
* or-2334 use primitive string io vCode in wolverine messages ([ee5ba35](https://github.com/informatievlaanderen/association-registry/commit/ee5ba357d4c511a605dbdebd9095c62931c1927e))


### Features

* or-2334 add aanvaarde vereniging to corresponderende vcodes of authentieke vereniging ([6ff6cc6](https://github.com/informatievlaanderen/association-registry/commit/6ff6cc62262b3b0dd38ffd4a003925de483d7089))
* or-2334 add controller & command for markeer als dubbel van ([e4fa444](https://github.com/informatievlaanderen/association-registry/commit/e4fa44457088509af0d07b5bf48b8d47b1580c13))
* or-2334 complete beheer detail flow for markeer als dubbel van ([64ba6f1](https://github.com/informatievlaanderen/association-registry/commit/64ba6f1aaa3595582307ff0dd9233dc403855192))
* or-2334 implement public detail for dubbels ([2bdd8a9](https://github.com/informatievlaanderen/association-registry/commit/2bdd8a9d5519ed19075a55b5a07296bede228f6e))

## [8.183.1](https://github.com/informatievlaanderen/association-registry/compare/v8.183.0...v8.183.1) (2024-12-09)


### Bug Fixes

* or-2582 add delay when getting results inside projection tests ([f1b625d](https://github.com/informatievlaanderen/association-registry/commit/f1b625d012c6c675ba0e4d3f441ba5bc3dff9b29))
* or-2582 incorrect document session retrieval caused out-of-sync ([60fc370](https://github.com/informatievlaanderen/association-registry/commit/60fc370e43307f8d8d3b4e8aeb51dd4019e98539))
* or-2582 incorrect read location for historiek ([20bb261](https://github.com/informatievlaanderen/association-registry/commit/20bb2617a3f841a29006fa045084d714108d89a3))
* or-2582 temporary fix for the marten time gapping with projections ([a4721f8](https://github.com/informatievlaanderen/association-registry/commit/a4721f84c7614c62e861813f68184efd477c274a))
* or-2582 use seperate appsettings for beheer and publiek hosts ([909950c](https://github.com/informatievlaanderen/association-registry/commit/909950c1ca466604d052ffdd0f7a2a25fffd4351))
* or-2582 use seperate appsettings for beheer and publiek hosts ([ce394b4](https://github.com/informatievlaanderen/association-registry/commit/ce394b40084c479255686cab1654f67de177325e))

# [8.183.0](https://github.com/informatievlaanderen/association-registry/compare/v8.182.3...v8.183.0) (2024-12-09)


### Features

* or-2605 add marten/wolverine metrics ([1ba85f6](https://github.com/informatievlaanderen/association-registry/commit/1ba85f6367b33754891b9a73813dddb5173e098e))

## [8.182.3](https://github.com/informatievlaanderen/association-registry/compare/v8.182.2...v8.182.3) (2024-12-06)


### Bug Fixes

* or-2595 failed messages exceptions are sent to dlq ([bf44b16](https://github.com/informatievlaanderen/association-registry/commit/bf44b166d5537910f90328328077fe170f8cd6c7))

## [8.182.2](https://github.com/informatievlaanderen/association-registry/compare/v8.182.1...v8.182.2) (2024-12-04)


### Bug Fixes

* or-2596 make sure gemeentenaam serializes only to its value ([400fbfb](https://github.com/informatievlaanderen/association-registry/commit/400fbfbdfef24cea8cbf3a675d2d8bbdc89f73e3))

## [8.182.1](https://github.com/informatievlaanderen/association-registry/compare/v8.182.0...v8.182.1) (2024-12-03)


### Bug Fixes

* or-2472 add OverkoepelendeGrarConsumerMessageHandler to wolverineExtensions ([a177f34](https://github.com/informatievlaanderen/association-registry/commit/a177f342f2f38ed9ac230618331c7539232ff977))

# [8.182.0](https://github.com/informatievlaanderen/association-registry/compare/v8.181.1...v8.182.0) (2024-12-03)


### Bug Fixes

* or-2472 fix missing registrations, add handler for sqs ([d161f6d](https://github.com/informatievlaanderen/association-registry/commit/d161f6dd2c636199fdabe3e5fe2fe7a25ac4cda1))
* or-2472 group with destination adres idÃ ([959085a](https://github.com/informatievlaanderen/association-registry/commit/959085a7ef76a58e02fb8c97faff183553c62ad8))
* or-2472 return IQueryAble for locatie lookup ([af0453c](https://github.com/informatievlaanderen/association-registry/commit/af0453c46b2948da6d5af026b0fbb347580e5dfa))


### Features

* or-2472 add registration for ITeHeradresserenLocatiesFinder ([d723f42](https://github.com/informatievlaanderen/association-registry/commit/d723f42aa39cf15e7e5a1cc87c5a516d6d72b054))
* or-2472 complete implementation of TeHeradresserenLocatiesFinder ([487dc9e](https://github.com/informatievlaanderen/association-registry/commit/487dc9e3c47f08e50ee60729a56bf61f136612ae))
* or-2472 consume extra events for fusies ([857763e](https://github.com/informatievlaanderen/association-registry/commit/857763e322b0798e7e1916b4ffcb07ccf50d4811))
* or-2472 implement AddressMergerHandler ([37ec964](https://github.com/informatievlaanderen/association-registry/commit/37ec9643cbeaeb3e705f455360c96042d8de7de7))
* or-2472 implement idempotencykey to heradresseerMessage for fusies ([ab30a9a](https://github.com/informatievlaanderen/association-registry/commit/ab30a9aaf8e6afab81e5f7a3f98d50cd0a87aa5b))
* or-2472 implement TeOnkoppelenLocatieHandler ([f3b7028](https://github.com/informatievlaanderen/association-registry/commit/f3b702849dbc87c4e5143c4a6196f1a0c1b3c226))
* or-2472 implement TeOntkoppelenLocatieHandler ([6a2981d](https://github.com/informatievlaanderen/association-registry/commit/6a2981de1b7cd9aec1c3f677eb7e6c3cf7a7f593))
* or-2472 introduce TeHeradresserenLocatiesFinder ([4d271c2](https://github.com/informatievlaanderen/association-registry/commit/4d271c290e4cab02e933a4115b6f084176e768b6))
* or-2472 introduce TeOntkoppelenAdresHandler ([155a2a7](https://github.com/informatievlaanderen/association-registry/commit/155a2a7eda7c9c5740a22a3be86a1f86c0ac68ce))
* or-2472 return LocatieLookupData instead of the LocatieLookupDocuments ([59185fe](https://github.com/informatievlaanderen/association-registry/commit/59185fe20c559044de1e760c687d14afecb65ece))
* or-2472 use correct handler depending on destination adres ([64ce835](https://github.com/informatievlaanderen/association-registry/commit/64ce83556a6f6f4c47f3eca9a2cd6d1e28a0b91f))
* or-2472 use wrapper event to allow dynamic routing on same queue ([b7ed63f](https://github.com/informatievlaanderen/association-registry/commit/b7ed63f0399627d9664c78b2a19e812b67fe454e))

## [8.181.1](https://github.com/informatievlaanderen/association-registry/compare/v8.181.0...v8.181.1) (2024-11-26)


### Bug Fixes

* or-2558 add JsonLdMetadata to beheer detail ([e015f1f](https://github.com/informatievlaanderen/association-registry/commit/e015f1ff956b7a31d15a8bbf6f2e2e8c1e8f4eca))

# [8.181.0](https://github.com/informatievlaanderen/association-registry/compare/v8.180.0...v8.181.0) (2024-11-26)


### Bug Fixes

* or-2578 rename detail vereniging controller ([6685a1f](https://github.com/informatievlaanderen/association-registry/commit/6685a1fd767bc862958877aad5847362a5448ad1))
* or-2578 revert context adaptation ([5e76bd3](https://github.com/informatievlaanderen/association-registry/commit/5e76bd3cd38b741b73a4219d1f4d28c809a3eb25))


### Features

* or-2577 add werkingsgebieden in detail get all response ([a9b8f98](https://github.com/informatievlaanderen/association-registry/commit/a9b8f98f291f12369f7c1dd243ba9b4623b6c7a1))
* or-2578 remove Naam from lidmaatschappen inside DetailAll response models ([7a7e775](https://github.com/informatievlaanderen/association-registry/commit/7a7e7757ef076bc119c9263a637e4b90446f751b))

# [8.180.0](https://github.com/informatievlaanderen/association-registry/compare/v8.179.2...v8.180.0) (2024-11-26)


### Features

* or-2558 add new events for werkingsgebieden bepaald, niet bepaald, niet van toepassing ([9f8cf75](https://github.com/informatievlaanderen/association-registry/commit/9f8cf7506eb3679c039096fc8e91065b823886e1))
* or-2558 add new werkingsgebieden events inside vereniging state ([b3a7aa8](https://github.com/informatievlaanderen/association-registry/commit/b3a7aa8a7dcbe0ed6bb15b87ba5ce86637663aa9))
* or-2558 implement registreer fv werkingsgebieden with new events ([7b8d95b](https://github.com/informatievlaanderen/association-registry/commit/7b8d95b712ebff0f79222ab83d53a9802904380f))
* or-2558 introduce new events for werkingsgebieden ([7f8026e](https://github.com/informatievlaanderen/association-registry/commit/7f8026e31325162dae309e88a9f250b21754ee04))

## [8.179.2](https://github.com/informatievlaanderen/association-registry/compare/v8.179.1...v8.179.2) (2024-11-26)


### Bug Fixes

* or-2558 check if locatie is already present when appending ([fe8e4d3](https://github.com/informatievlaanderen/association-registry/commit/fe8e4d3810dd8229eb880f047f47602d8f5456db))
* or-2558 show less werkingsgebieden for patch kbo requestexample ([dce44bc](https://github.com/informatievlaanderen/association-registry/commit/dce44bcc3831ee79d7ca9ab408889c4e2b7bc636))

## [8.179.1](https://github.com/informatievlaanderen/association-registry/compare/v8.179.0...v8.179.1) (2024-11-20)


### Bug Fixes

* or-2453 change response WerkingsgebiedenResponseExamples public api ([bded4f7](https://github.com/informatievlaanderen/association-registry/commit/bded4f7b76ec7846a18b10c7de7408ba81e71004))

# [8.179.0](https://github.com/informatievlaanderen/association-registry/compare/v8.178.1...v8.179.0) (2024-11-20)


### Bug Fixes

* or-2558 conditionally check werkingsgebieden inside validators only when not null ([14a9b3d](https://github.com/informatievlaanderen/association-registry/commit/14a9b3ddb9070b219b478cea85e7bbce893d06ca))
* or-2558 move files for public parameter api and provide multiple examples for werkingsgebieden ([ea03d68](https://github.com/informatievlaanderen/association-registry/commit/ea03d68f79cd3505f5897ac23220e5642fb97f23))
* or-2558 move files for public parameter api and provide multiple examples for werkingsgebieden ([cf8a344](https://github.com/informatievlaanderen/association-registry/commit/cf8a3446d82d6456a223973e74f1869980f41011))
* or-2558 support loading verenigingen with obsolete werkingsgebieden in events ([5b49e70](https://github.com/informatievlaanderen/association-registry/commit/5b49e70a0d0e01cd50226c73ccd61567c2dcc6b7))
* or-2558 use when clause in RegistreerFeitelijkeVerenigingRequestValidator to simplify validator ([14906d7](https://github.com/informatievlaanderen/association-registry/commit/14906d7d69334ccd3d714c735d728973b8a1b1d1))
* or-2558 validation for NVT werkingsgebied code in domain and request validator ([65db196](https://github.com/informatievlaanderen/association-registry/commit/65db1962499adf123c52653a7f19940951be2995))


### Features

* or-2558 add werkingsgebied Brussels Hoofdstedelijk Gewest ([9f076e1](https://github.com/informatievlaanderen/association-registry/commit/9f076e1cdb24a60fc09d915db985ee7c418d7206))
* or-2558 allow NVT for werkingsgebieden ([a8e1a63](https://github.com/informatievlaanderen/association-registry/commit/a8e1a63380131aaaa288c8275e384e45b0344d4c))
* or-2558 remove NUTS1 codes and introduce NVT code ([ce90da3](https://github.com/informatievlaanderen/association-registry/commit/ce90da366b3b06f5381ea0706d834c5f10113bfc))
* or-2558 update WijzigBasisgegevensRequestValidator to include rules for NVT werkingsgebied ([9cc3ac3](https://github.com/informatievlaanderen/association-registry/commit/9cc3ac3ff0c6f3ee40009083cb2a1e55dfd7af7e))

## [8.178.1](https://github.com/informatievlaanderen/association-registry/compare/v8.178.0...v8.178.1) (2024-11-19)


### Bug Fixes

* or-2453 remove json-ld properties on werkingsgebied response models ([3991d56](https://github.com/informatievlaanderen/association-registry/commit/3991d5604a3ab87d9115fd0300e013bffe4ddbe4))

# [8.178.0](https://github.com/informatievlaanderen/association-registry/compare/v8.177.0...v8.178.0) (2024-11-19)


### Bug Fixes

* or-2560 use vcode instead of anderevereniging to create json ld id for lidmaatschap ([2971c2d](https://github.com/informatievlaanderen/association-registry/commit/2971c2dc7ed201a377d29f2ba6ee5881327f82a5))


### Features

* or-2560 add json ld mapping for lidmaatschap publiek detail ([848b0aa](https://github.com/informatievlaanderen/association-registry/commit/848b0aa00af3b32159666353b1032d754f15ade8))
* or-2560 add json ld to lidmaatschap beheer detail & zoek ([ab022aa](https://github.com/informatievlaanderen/association-registry/commit/ab022aa620fcb2316048f681dd64aa1406f10406))
* or-2560 add lidmaatschap json ld for publiek zoeken ([f174d6c](https://github.com/informatievlaanderen/association-registry/commit/f174d6c27bc19a071a2c8995885c57834d29e623))

# [8.177.0](https://github.com/informatievlaanderen/association-registry/compare/v8.176.0...v8.177.0) (2024-11-18)


### Bug Fixes

* or-2553 add static list of NUTS0, NUTS1, NUTS2 codes ([c96e911](https://github.com/informatievlaanderen/association-registry/commit/c96e91168c6d87224d639906da5e857cef7cb9c1))


### Features

* or-2453 add endpoint for supported werkingsgebieden ([283e275](https://github.com/informatievlaanderen/association-registry/commit/283e2751ba9ed74157b6cfae0a6e51467067a166))
* or-2553 add nuts lau reader for werkingsgebieden ([9bff510](https://github.com/informatievlaanderen/association-registry/commit/9bff510931115aa7acf41c278868ddf4c9b84a7d))
* or-2553 change order of possible werkingsgebieden ([8bb45a6](https://github.com/informatievlaanderen/association-registry/commit/8bb45a6fed076a410f93d9c1613af98e3e1add42))
* or-2560 add lidmaatschappen to json-ld context ([e26656f](https://github.com/informatievlaanderen/association-registry/commit/e26656f8f572c7050dd1b49b4b5fe7e432ad7d14))

# [8.176.0](https://github.com/informatievlaanderen/association-registry/compare/v8.175.2...v8.176.0) (2024-11-14)


### Features

* or-2553 add script to fetch nuts lau codes for postal codes ([a90c238](https://github.com/informatievlaanderen/association-registry/commit/a90c238a9b462cbb4ace78a7b39853f5eda4643c))

## [8.175.2](https://github.com/informatievlaanderen/association-registry/compare/v8.175.1...v8.175.2) (2024-11-13)


### Bug Fixes

* or-2071 remove paket install from workflows ([bcf9768](https://github.com/informatievlaanderen/association-registry/commit/bcf97683fd561e93e94cb74cd81252a5dcd7f5d2))
* or-2071 show actual total count even when larger result set than ([7c69768](https://github.com/informatievlaanderen/association-registry/commit/7c69768d5387ded664da2387f7695bf5422d0b53))
* or-2517 change response historiek for lidmaatschappen ([5759ce8](https://github.com/informatievlaanderen/association-registry/commit/5759ce882b8f46fbec9b6cdf28a0c15c1d8d5050))
* or-2517 incorrect usings inside swagger documentation tests ([66af4df](https://github.com/informatievlaanderen/association-registry/commit/66af4df40dfc61e98fb0d759b13ca289ebbf3e09))
* or-2517 prevent lidmaatschapid to skip numbers because of update events ([7dde17c](https://github.com/informatievlaanderen/association-registry/commit/7dde17cf9d183c18c1e2f64aa4811aab07d86c74))
* **publicapi:** or-2071 show actual total count even when larger result set than context limit ([4a9eb5a](https://github.com/informatievlaanderen/association-registry/commit/4a9eb5a7495139ee49b132e35b6ccc7d06366a56))

## [8.175.1](https://github.com/informatievlaanderen/association-registry/compare/v8.175.0...v8.175.1) (2024-11-07)


### Bug Fixes

* or-1913 use text mapping for lidmaatschap data ([2c6c794](https://github.com/informatievlaanderen/association-registry/commit/2c6c79467bba867cc28149e8025ab704963a547b))

# [8.175.0](https://github.com/informatievlaanderen/association-registry/compare/v8.174.0...v8.175.0) (2024-11-07)


### Bug Fixes

* or-2517 add lidmaatschappen to swagger examples publiek zoeken ([c5a80d8](https://github.com/informatievlaanderen/association-registry/commit/c5a80d8caee2ead33894abe2bdb3231f5c8633b2))


### Features

* implement VerwijderLidmaatschap beheer zoeken ([695ce28](https://github.com/informatievlaanderen/association-registry/commit/695ce28cf40977cb53244c7abfe045dc5c934135))
* or-1913 add example for lidmaatschappen in public detail ([5107d99](https://github.com/informatievlaanderen/association-registry/commit/5107d996456d3a4978ba091603f950cbdf368614))
* or-2517 add beheer zoeken for WijzigLidmaatschap ([404f19a](https://github.com/informatievlaanderen/association-registry/commit/404f19abf89e42891ffea7a181c77b410d50dfb6))
* or-2517 implement LidmaatschapWerdToegevoegd on publiek zoeken ([352c987](https://github.com/informatievlaanderen/association-registry/commit/352c98735292792c63a88d9075e8f0235aad14a3))
* or-2517 implement VerwijderLidmaatschap for publiek zoeken ([5927259](https://github.com/informatievlaanderen/association-registry/commit/592725981f824f441576d9c3ad7586ac074421dc))
* or-2517 implement WijzigLidmaatschap for publiek zoeken ([34d7524](https://github.com/informatievlaanderen/association-registry/commit/34d7524ac407c7ed463f2d14f466e3c82cf6d58c))
* or-2518 implement powerbi lidmaatschappen ([ee62a54](https://github.com/informatievlaanderen/association-registry/commit/ee62a54eeb32602c2efadff494f6f5fb3e988d00))
* or-2540 add example for lidmaatschappen in admin detail ([1efcbe3](https://github.com/informatievlaanderen/association-registry/commit/1efcbe38cd5230c3d851692d87e74b1cc510b7e9))

# [8.174.0](https://github.com/informatievlaanderen/association-registry/compare/v8.173.1...v8.174.0) (2024-11-07)


### Features

* or-2517 add historiek for VerwijderLidmaatschap ([4bcb8a5](https://github.com/informatievlaanderen/association-registry/commit/4bcb8a5654f4a0e37f1ecc82f46acec3947fa463))
* or-2517 add historiek for VoegLidmaatschapToe ([5a2a37b](https://github.com/informatievlaanderen/association-registry/commit/5a2a37b9cca2cf41e11b0d8f315a9c807f5390a3))
* or-2517 add historiek voor WijzigLidmaatschap ([3c05c50](https://github.com/informatievlaanderen/association-registry/commit/3c05c505da267c24a83cc55c08cfb4178a8e4b2f))
* or-2517 add lidmaatschappen to swagger examples beheer zoek ([91360fe](https://github.com/informatievlaanderen/association-registry/commit/91360fe688c85fb5929a6ee7356621284ec15097))
* or-2517 add VoegLidmaatschapToe to beheer zoeken ([25c01ce](https://github.com/informatievlaanderen/association-registry/commit/25c01ce0b3e5a8f8aab472c0b96bea1aea09fca9))
* or-2517 implement lidmaatschap werd toegevoegd in public detail ([fe3b448](https://github.com/informatievlaanderen/association-registry/commit/fe3b44888bbd1b26e12f774ddae09d2efcbf854c))
* or-2517 lidmaatschap wijzigen & verwijderen in publiek detail ([bb37162](https://github.com/informatievlaanderen/association-registry/commit/bb3716227cbe70de0f3fc0a180c0f8589fb7dfa6))

## [8.173.1](https://github.com/informatievlaanderen/association-registry/compare/v8.173.0...v8.173.1) (2024-11-07)


### Bug Fixes

* or-2515 add validation error for wijzig lidmaatschap request when null ([07c1ff0](https://github.com/informatievlaanderen/association-registry/commit/07c1ff09e6957b6f5b4e180cdd1c6dfb8b6785e4))
* or-2515 return 200 when no changes on wijzig lidmaatschap ([bee0391](https://github.com/informatievlaanderen/association-registry/commit/bee039170a37155d28960572fc177b3bf3932339))

# [8.173.0](https://github.com/informatievlaanderen/association-registry/compare/v8.172.2...v8.173.0) (2024-11-06)


### Features

* or-2514 add AndereVerenigingNaam to VoegLidmaatschapToe event ([c92cf37](https://github.com/informatievlaanderen/association-registry/commit/c92cf37d3499569401fb3127148b042faecc4b61))
* or-2514 return vereniging namen for lidmaatschap detail ([6a1806d](https://github.com/informatievlaanderen/association-registry/commit/6a1806d25db305515557a313b882d444fdb3bee7))

## [8.172.2](https://github.com/informatievlaanderen/association-registry/compare/v8.172.1...v8.172.2) (2024-11-06)


### Bug Fixes

* or-2514 correct validation error message for voeg lidmaatschap toe ([4b0b16c](https://github.com/informatievlaanderen/association-registry/commit/4b0b16ce7217b4416144fb2b8992718c129ca4a9))
* or-2514 make Identificatie & Beschrijving default empty string ([07c07ee](https://github.com/informatievlaanderen/association-registry/commit/07c07eef3ec600570fe60bcd1913bee3fce01292))
* or-2514 make identificatie and beschrijving nullable on VoegLidmaatschapToeRequest ([7109782](https://github.com/informatievlaanderen/association-registry/commit/71097825a051b5ffbbe8a14af3f67bf27c10a437))
* or-2514 rename lidmaatschap id ([aa52486](https://github.com/informatievlaanderen/association-registry/commit/aa524861c2ad6abfd04ac0a375266474f29c56a3))

## [8.172.1](https://github.com/informatievlaanderen/association-registry/compare/v8.172.0...v8.172.1) (2024-11-05)


### Bug Fixes

* or-2515 set validation error on correct property name ([55cd49e](https://github.com/informatievlaanderen/association-registry/commit/55cd49ea94178cd8d93efc8496dae94ab658292e))
* or-2515 use patch instead of put for wijzig lidmaatschap ([49ee881](https://github.com/informatievlaanderen/association-registry/commit/49ee8811034c4b1dcb0231162a274f67ef594bbe))

# [8.172.0](https://github.com/informatievlaanderen/association-registry/compare/v8.171.0...v8.172.0) (2024-11-04)


### Bug Fixes

* or-2515 set andereVereniging naam to string.empty for now ([003c1e2](https://github.com/informatievlaanderen/association-registry/commit/003c1e2eb3f0e296ccace213a857bb7f84b787fc))


### Features

* or-2515 implement wijzig lidmaatschap ([9a06985](https://github.com/informatievlaanderen/association-registry/commit/9a06985d10d6ace882ce6cf54047d0fb65aa81ad))
* or-2515 use PUT semantics for changing lidmaatschappen ([cb61d1c](https://github.com/informatievlaanderen/association-registry/commit/cb61d1ce910ebd0df76cfa4ded189598f81d7e1c))

# [8.171.0](https://github.com/informatievlaanderen/association-registry/compare/v8.170.0...v8.171.0) (2024-10-31)


### Features

* or-2516 finish implement deleting a lidmaatschap ([eca5c9a](https://github.com/informatievlaanderen/association-registry/commit/eca5c9ac653a7bf49c8456b75fe8c9cd0bfddc08))
* or-2516 implement deleting a lidmaatschap ([a25954b](https://github.com/informatievlaanderen/association-registry/commit/a25954b40765f8aaad424018c375d5f921b5b906))

# [8.170.0](https://github.com/informatievlaanderen/association-registry/compare/v8.169.0...v8.170.0) (2024-10-31)


### Bug Fixes

* or-2515 use route parameter for lidmaatschap id instead inside request model ([80e8f7f](https://github.com/informatievlaanderen/association-registry/commit/80e8f7fc5df43b055c8c8a1f4f2a2a5c225bdcb0))
* or-2516 use route parameter for lidmaatschap id on HttpDelete instead of inside request model ([465c4d8](https://github.com/informatievlaanderen/association-registry/commit/465c4d882376b91d73b662d506253f0a4f632adf))


### Features

* or-2521 move adding lidmaatschap to vereniging of any kind ([6cfa651](https://github.com/informatievlaanderen/association-registry/commit/6cfa651311fa1de3c6b91503d2342aaf0c5f18e9))
* or-2521 prevent lidmaatschap referring to self ([0009605](https://github.com/informatievlaanderen/association-registry/commit/00096050601df6d8a1a22d19c37af9de438898e3))

# [8.169.0](https://github.com/informatievlaanderen/association-registry/compare/v8.168.0...v8.169.0) (2024-10-30)


### Bug Fixes

* or-2515 temporary hide endpoint for wijzig lidmaatschap ([7355329](https://github.com/informatievlaanderen/association-registry/commit/73553296173628c5430fac74da00efcbd1f77c69))
* or-2516 use HttpDelete for verwijder lidmaatschap ([e8a3598](https://github.com/informatievlaanderen/association-registry/commit/e8a35986dfc2d1728b4f7f055b68555c61c6ccc3))


### Features

* or-2514 add validator for voeg lidmaatschap toe request ([2b5f01c](https://github.com/informatievlaanderen/association-registry/commit/2b5f01c3480483afa020ae9a73d094b09474ff7c))
* or-2515 wijzig lidmaatschap request validation ([01b0ee4](https://github.com/informatievlaanderen/association-registry/commit/01b0ee40857d8eafde28e364fabbf0a3536c1824))
* or-2516 request model and validation for verwijder lidmaatschap ([6827925](https://github.com/informatievlaanderen/association-registry/commit/68279250d6563af1d9c0ae913be387fff4dcc9da))
* or-2519 dont allow to add lidmaatschap to verwijderde andere vereniging ([948cdf3](https://github.com/informatievlaanderen/association-registry/commit/948cdf3356a14d3a3d0969c8c951a6f94abe6448))

# [8.168.0](https://github.com/informatievlaanderen/association-registry/compare/v8.167.1...v8.168.0) (2024-10-30)


### Bug Fixes

* or-2514 make datamember descriptions more uniform ([ef41c4b](https://github.com/informatievlaanderen/association-registry/commit/ef41c4b769483ed14e40e0902cb1d2af459e6c70))


### Features

* or-2246 format dates consistently ([ef971ed](https://github.com/informatievlaanderen/association-registry/commit/ef971ed9ca000bae1550f2d24af8d7abd8ef13a5))
* or-2514 implement voeg lidmaatschap toe ([4866126](https://github.com/informatievlaanderen/association-registry/commit/48661263944cedbd2726e626f8004046089691d7))

## [8.167.1](https://github.com/informatievlaanderen/association-registry/compare/v8.167.0...v8.167.1) (2024-10-29)

# [8.167.0](https://github.com/informatievlaanderen/association-registry/compare/v8.166.0...v8.167.0) (2024-10-24)


### Features

* or-2451 add werkingsgebieden to powerbi export ([e704458](https://github.com/informatievlaanderen/association-registry/commit/e704458cb536debb5bdca96b1bf613e5c4d95643))

# [8.166.0](https://github.com/informatievlaanderen/association-registry/compare/v8.165.1...v8.166.0) (2024-10-23)


### Bug Fixes

* or-2249 broken build due to refactor ([82eed82](https://github.com/informatievlaanderen/association-registry/commit/82eed82eba8c404e1269707bea05921dbaacde07))
* or-2249 document the swagger responses for publiek detail all ([fafe8c6](https://github.com/informatievlaanderen/association-registry/commit/fafe8c6aee46533ba2178e51b53ecc74bed6f32c))
* or-2249 register query for public api ([922641e](https://github.com/informatievlaanderen/association-registry/commit/922641ef49fc0d9664e33abbbed461d900849121))


### Features

* or-2468 change limit beschrijving contactgegeven to 128 char ([50abbd3](https://github.com/informatievlaanderen/association-registry/commit/50abbd3a1ec4af210de7cf22d64b09a58d2c99dd))
* or-2468 change limit locatie naam to 128 char ([6fc1213](https://github.com/informatievlaanderen/association-registry/commit/6fc1213fa0a65130b83c7c83005a4d2bd83b4c2c))

## [8.165.1](https://github.com/informatievlaanderen/association-registry/compare/v8.165.0...v8.165.1) (2024-10-21)


### Bug Fixes

* or-2246 validator for verenigingen per insz request ([508a4b0](https://github.com/informatievlaanderen/association-registry/commit/508a4b038d2711b3c4f35eef2e0218a8719dd330))

# [8.165.0](https://github.com/informatievlaanderen/association-registry/compare/v8.164.0...v8.165.0) (2024-10-21)


### Features

* or-2246 implement domain for acm bevraging ([3922506](https://github.com/informatievlaanderen/association-registry/commit/3922506c4c57f2cab9cd969d35ab80529ef6951a))

# [8.164.0](https://github.com/informatievlaanderen/association-registry/compare/v8.163.0...v8.164.0) (2024-10-18)


### Bug Fixes

* or-2246 correct swagger docs wrt vertegenwoordigerid ([a969754](https://github.com/informatievlaanderen/association-registry/commit/a96975482d28839cdb6501c5964a33c67a1f18f0))


### Features

* or-2246 add kbo nummers to request and response acm api ([de69f36](https://github.com/informatievlaanderen/association-registry/commit/de69f36be746333aa5caf2de858ab2b4ddf3ad8f))
* or-2246 complete documentation on verenigingen per insz controller ([1704990](https://github.com/informatievlaanderen/association-registry/commit/1704990db6da079106922ef11b91aa4452f53379))
* or-2246 pass kbo request data to verenigingen per kbo service ([60ef5a3](https://github.com/informatievlaanderen/association-registry/commit/60ef5a3b3a29934da8eaaf7576e03e5f7883b9e8))
* or-2246 provide old and new way to check insz for acm ([12f61b1](https://github.com/informatievlaanderen/association-registry/commit/12f61b13b18cd6b8669c4345287317ac339cd84d))
* or-2246 use request object io query param for insz ([909d8ed](https://github.com/informatievlaanderen/association-registry/commit/909d8ed2e20d0d57bf5a6b4136ec6a8618ee6c5e))

# [8.163.0](https://github.com/informatievlaanderen/association-registry/compare/v8.162.4...v8.163.0) (2024-10-15)


### Bug Fixes

* or-2249 comment detail all and change detail all to s3 ([212aa94](https://github.com/informatievlaanderen/association-registry/commit/212aa94f774a22be908ae27b2e8e670b23c3b67d))


### Features

* or-2249 comment unused tests ([421832e](https://github.com/informatievlaanderen/association-registry/commit/421832ef1902f256cbc0d5a62d4cb57d4ec45c07))

## [8.162.4](https://github.com/informatievlaanderen/association-registry/compare/v8.162.3...v8.162.4) (2024-10-15)


### Bug Fixes

* or-2249 change lblod to data.vlaanderen.be on context ([e52cfe8](https://github.com/informatievlaanderen/association-registry/commit/e52cfe835f7f0d766fb7785d93119123eb10f06b))

## [8.162.3](https://github.com/informatievlaanderen/association-registry/compare/v8.162.2...v8.162.3) (2024-10-14)


### Bug Fixes

* or-2487 fix allowing empty doelgroep on wijzig basisgegevens ([d097ca9](https://github.com/informatievlaanderen/association-registry/commit/d097ca9fdea071f1cc38e82ee1661398d463299f))

## [8.162.2](https://github.com/informatievlaanderen/association-registry/compare/v8.162.1...v8.162.2) (2024-10-12)


### Bug Fixes

* allow 5 minutes instead of one hour of access to the S3 bucket for publiek detail all" ([679f13d](https://github.com/informatievlaanderen/association-registry/commit/679f13d20301187374df5c01bb59a6e300736263))
* allow only 5 minutes for presigned url results for S3 ([32b7cf6](https://github.com/informatievlaanderen/association-registry/commit/32b7cf60ae016a082d8d51beed6e8e191f1cece4))

## [8.162.1](https://github.com/informatievlaanderen/association-registry/compare/v8.162.0...v8.162.1) (2024-10-12)


### Bug Fixes

* incorrect presigned url for S3 object ([f943bad](https://github.com/informatievlaanderen/association-registry/commit/f943badeb7ff1cacfe56ceb6022b7018afebf0be))

# [8.162.0](https://github.com/informatievlaanderen/association-registry/compare/v8.161.0...v8.162.0) (2024-10-12)


### Features

* add s3 export into publiek detail all ([50059cc](https://github.com/informatievlaanderen/association-registry/commit/50059cc9ca672d79660a4f1183a726f725774d82))

# [8.161.0](https://github.com/informatievlaanderen/association-registry/compare/v8.160.0...v8.161.0) (2024-10-12)


### Features

* add endpoint which writes to s3 and gives redirect url for publiek detail all ([13aaf72](https://github.com/informatievlaanderen/association-registry/commit/13aaf72b1ea2860f8301ddb5d83a91ca843dd3d8))

# [8.160.0](https://github.com/informatievlaanderen/association-registry/compare/v8.159.2...v8.160.0) (2024-10-11)


### Features

* or-2249 add deletedAt on teverwijderden verenigingen publiek get all ([2f3beb8](https://github.com/informatievlaanderen/association-registry/commit/2f3beb8014c904d8668816f4a55595e863c2408f))

## [8.159.2](https://github.com/informatievlaanderen/association-registry/compare/v8.159.1...v8.159.2) (2024-10-11)


### Bug Fixes

* or-2482 fix empty request validation error on wijzig rechtspersoon basisgegevens werkingsgebieden ([644c8de](https://github.com/informatievlaanderen/association-registry/commit/644c8def5884f2b7c5b5edf030ce6a52300f4668))

## [8.159.1](https://github.com/informatievlaanderen/association-registry/compare/v8.159.0...v8.159.1) (2024-10-10)


### Bug Fixes

* or-2449 fix empty request validation error on wijzig basisgegevens werkingsgebieden ([84894b8](https://github.com/informatievlaanderen/association-registry/commit/84894b8d9cca3a55127b438a4094b93d65714707))

# [8.159.0](https://github.com/informatievlaanderen/association-registry/compare/v8.158.0...v8.159.0) (2024-10-10)


### Bug Fixes

* or-2450 accommodate Roepnaam inside response models and projections after wijzig basisgegevens KBO ([4140f81](https://github.com/informatievlaanderen/association-registry/commit/4140f81453bae40644528f4a05b82abed6dd12b7))
* or-2450 add validation for duplicate entries inside werkingsgebieden ([4a39648](https://github.com/informatievlaanderen/association-registry/commit/4a39648ed23a641b259fafb04518848bd4044c14))
* or-2450 validator was null checking incorrect property ([f7ce6c2](https://github.com/informatievlaanderen/association-registry/commit/f7ce6c2e5b1fc858d6f469bd1141462ce01730e8))
* or-2450 validator WijzigBasisgegevensRequestValidator did not handle null very well ([d0a5e0f](https://github.com/informatievlaanderen/association-registry/commit/d0a5e0f5fa0057f0be5fde7a293b2e6b874ddf27))


### Features

* or-2450 add werkingsbgebieden for verenigingen uit KBO ([05ee46a](https://github.com/informatievlaanderen/association-registry/commit/05ee46a21de2880ec36897ca67615c5433232962))

# [8.158.0](https://github.com/informatievlaanderen/association-registry/compare/v8.157.0...v8.158.0) (2024-10-09)


### Bug Fixes

* or-2449 initialize empty werkingsgebied array on registreer kbo vereniging ([de9ff2c](https://github.com/informatievlaanderen/association-registry/commit/de9ff2c1a041b6f8e9541a574982b2bd769df0ee))


### Features

* or-2449 add validation for wijzig basisgegevens werkingsgebieden ([96a8895](https://github.com/informatievlaanderen/association-registry/commit/96a88957e200a82d43592c08d1c8298694cfa6bf))
* or-2449 add werkingsgebieden to state and complete e2e wijzig basisgegevens ([0f35d31](https://github.com/informatievlaanderen/association-registry/commit/0f35d319a5e2cf655bf90866b9b9d9ffa87b90a0))
* or-2449 add werkingsgebieden wijzig basisgegevens to publiek zoeken ([2a766e5](https://github.com/informatievlaanderen/association-registry/commit/2a766e5e392396c4b2abdd83033243f4cedc3712))

# [8.157.0](https://github.com/informatievlaanderen/association-registry/compare/v8.156.1...v8.157.0) (2024-10-08)


### Bug Fixes

* or-2448 add werkingsgebieden to beheer zoeken response example ([ab7a753](https://github.com/informatievlaanderen/association-registry/commit/ab7a7534a0cf9c5aa442dfc586d0a2b359199295))


### Features

* or-2448 add gebeurtenissen to historiek ([f9ac86b](https://github.com/informatievlaanderen/association-registry/commit/f9ac86b820371183c27ebbac175f7a17b0ca76db))
* or-2448 add werkingsgebieden to beheer zoeken ([21b89ac](https://github.com/informatievlaanderen/association-registry/commit/21b89ace34ae126bd50014d25a2d7c35b6d9452f))

## [8.156.1](https://github.com/informatievlaanderen/association-registry/compare/v8.156.0...v8.156.1) (2024-10-08)


### Bug Fixes

* or-2473 add swagger docs for accepted location header ([b206b07](https://github.com/informatievlaanderen/association-registry/commit/b206b07c022a11872e8b210fd553b46b4e42db9b))

# [8.156.0](https://github.com/informatievlaanderen/association-registry/compare/v8.155.0...v8.156.0) (2024-10-07)


### Bug Fixes

* or-2447 add werkingsgebied to all examples ([896ba97](https://github.com/informatievlaanderen/association-registry/commit/896ba9744e1dc5778a07e5b06eabd0ddeb68bff8))


### Features

* or-2447 add werkingsgebieden to publiek zoek ([0d36cf4](https://github.com/informatievlaanderen/association-registry/commit/0d36cf47674823c810dc73d620848444db4db6eb))

# [8.155.0](https://github.com/informatievlaanderen/association-registry/compare/v8.154.1...v8.155.0) (2024-10-07)


### Bug Fixes

* or-2446 fix article ([4a18c79](https://github.com/informatievlaanderen/association-registry/commit/4a18c79065176cddd35b5fec366b982c075067fc))
* or-2446 remove comment and change exception message ([f626431](https://github.com/informatievlaanderen/association-registry/commit/f626431efb9f3c672a041b116ab89d07946e7b94))


### Features

* or-2446 add json ld to rbeheerdetail responsee ([ecffe34](https://github.com/informatievlaanderen/association-registry/commit/ecffe3432f9d39ba020e5cb8b0c445f92cf9769a))
* or-2446 add projections for werkingsgebied registreer fv ([74fc893](https://github.com/informatievlaanderen/association-registry/commit/74fc8931242069e25aa8e73bc7626dce921842e8))
* or-2446 add request handling and mapping werkingsgebied ([bf0ff22](https://github.com/informatievlaanderen/association-registry/commit/bf0ff22566e3f976995a3951a817903d8cf08746))
* or-2446 add request response Werkingsgebied ([9be4fe2](https://github.com/informatievlaanderen/association-registry/commit/9be4fe231f94cce70b0557f631821e4dc4d289ea))
* or-2446 add werkingsgebieden for publiek detail ([191da35](https://github.com/informatievlaanderen/association-registry/commit/191da35aff01bf04f4c44018d676d57cadb9a7f4))
* or-2446 parse werkingsgebied from list of all werkingsgebied ([fbcda36](https://github.com/informatievlaanderen/association-registry/commit/fbcda3606ebd6a621eba0526e6c7808bc28c6699))

## [8.154.1](https://github.com/informatievlaanderen/association-registry/compare/v8.154.0...v8.154.1) (2024-10-03)


### Bug Fixes

* or-2316 remove port in url on returning ids when adding entities ([8c34774](https://github.com/informatievlaanderen/association-registry/commit/8c34774dacdda7b6bcc34ade9c28e54d5a58aa1f))

# [8.154.0](https://github.com/informatievlaanderen/association-registry/compare/v8.153.1...v8.154.0) (2024-10-02)


### Bug Fixes

* or-2315 add vcode to location header when adding vertegenwoordigerÃ ([2a4dbae](https://github.com/informatievlaanderen/association-registry/commit/2a4dbaea83ccd786b9c084508746ac2890886a0c))


### Features

* or-2315 return locatie id on adding locatie ([df57d6e](https://github.com/informatievlaanderen/association-registry/commit/df57d6ed9c75c099e0026e6cb3cd6b5cf315c2fd))
* or-2316 return contactgegeven id on adding contactegegeven ([a3ff720](https://github.com/informatievlaanderen/association-registry/commit/a3ff720450b64c79e16bcfb95fdf63676e2480c2))

## [8.153.1](https://github.com/informatievlaanderen/association-registry/compare/v8.153.0...v8.153.1) (2024-10-02)


### Bug Fixes

* or-2445 add AdresHeeftGeenVerschillenMetAdressenregister to ignore address events + update metadate in detail projection (WIP) ([4df4ce9](https://github.com/informatievlaanderen/association-registry/commit/4df4ce9ad69197f4bf8728efc6487de3b5c0e6bd))

# [8.153.0](https://github.com/informatievlaanderen/association-registry/compare/v8.152.1...v8.153.0) (2024-10-02)


### Features

* or-2314 return vertegenwoordigerid when adding vertegenwoordiger ([eb0849b](https://github.com/informatievlaanderen/association-registry/commit/eb0849b5363791ba3206f0ff4415df143e9c02c8))

## [8.152.1](https://github.com/informatievlaanderen/association-registry/compare/v8.152.0...v8.152.1) (2024-10-01)


### Bug Fixes

* or-2441 use stg instead of staging as environment name inside workflow files ([568ef49](https://github.com/informatievlaanderen/association-registry/commit/568ef49575d7d96dd2461b4987fad7782f55c205))

# [8.152.0](https://github.com/informatievlaanderen/association-registry/compare/v8.151.0...v8.152.0) (2024-10-01)


### Bug Fixes

* or-2440 change datacontract TeVerwijderenVereniging ([58be57f](https://github.com/informatievlaanderen/association-registry/commit/58be57fc817ce339021c3bc1f83c4d5d344d1828))
* or-2441 use new deployment and status api for staging environment ([57ea1d9](https://github.com/informatievlaanderen/association-registry/commit/57ea1d929219226925ddebe4b02dceed25fecace))


### Features

* or-2440 return te verwijderde verenigingen bij publiek detail all ([5b4f666](https://github.com/informatievlaanderen/association-registry/commit/5b4f666bffe49409fa20fe326a22f1f1b7896c6d))

# [8.151.0](https://github.com/informatievlaanderen/association-registry/compare/v8.150.1...v8.151.0) (2024-09-30)


### Features

* or-2421 check for duplicates with equivalence as soon as request validation ([e0d42be](https://github.com/informatievlaanderen/association-registry/commit/e0d42bead456ca75f08aace572cffe7e2c1d1154))

## [8.150.1](https://github.com/informatievlaanderen/association-registry/compare/v8.150.0...v8.150.1) (2024-09-27)


### Bug Fixes

* or-2441 force build ([a658271](https://github.com/informatievlaanderen/association-registry/commit/a658271faec0408105103d9c845aca49f7d1a4cc))
* update test manual ik4 with an application argument ([f2f08c7](https://github.com/informatievlaanderen/association-registry/commit/f2f08c75eca4f2264da18b2e9fff67b03c0abc2b))

# [8.150.0](https://github.com/informatievlaanderen/association-registry/compare/v8.149.0...v8.150.0) (2024-09-26)


### Features

* or-2441 add domain and project to aws commands ([451e9ff](https://github.com/informatievlaanderen/association-registry/commit/451e9ff1a7b39c7d035266c775f0eb25c6ad87d8))
* or-2441 add domain and project to manual deploy to tst ([05b44b7](https://github.com/informatievlaanderen/association-registry/commit/05b44b708645f8d5034cd906fdd313a2f7e5620f))

# [8.149.0](https://github.com/informatievlaanderen/association-registry/compare/v8.148.4...v8.149.0) (2024-09-26)


### Bug Fixes

* or-2421 change givenstraatnaam back to straatnaam ([6a8735f](https://github.com/informatievlaanderen/association-registry/commit/6a8735f85a0aa1ff81a62cbe4b315c70a63650a4))


### Features

* or-2421 remove non-alphanumeric when comparing adressesÃ ([4d948d9](https://github.com/informatievlaanderen/association-registry/commit/4d948d90ef2f6b544a886f6377d5f210dd22a8fc))
* or-2421 rename to AdresComponentNormalizer ([95d9a8d](https://github.com/informatievlaanderen/association-registry/commit/95d9a8dbc72f269cad448597b9a320120a114fc6))

## [8.148.4](https://github.com/informatievlaanderen/association-registry/compare/v8.148.3...v8.148.4) (2024-09-24)


### Bug Fixes

* or-2249 dont use array for streaming response publiek detail get all ([428712a](https://github.com/informatievlaanderen/association-registry/commit/428712aba263ef29eea4890975220d3b165c8525))

## [8.148.3](https://github.com/informatievlaanderen/association-registry/compare/v8.148.2...v8.148.3) (2024-09-24)


### Bug Fixes

* or-2438 don't show uitgeschreven verenigingen in publiek detail all ([707ece6](https://github.com/informatievlaanderen/association-registry/commit/707ece68cb47d523ffd12ccd41f1def74daa1dac))

## [8.148.2](https://github.com/informatievlaanderen/association-registry/compare/v8.148.1...v8.148.2) (2024-09-20)

## [8.148.1](https://github.com/informatievlaanderen/association-registry/compare/v8.148.0...v8.148.1) (2024-09-20)


### Bug Fixes

* or-2248 dont return gestopte verenigingen on publiek detail all ([062e6ab](https://github.com/informatievlaanderen/association-registry/commit/062e6abcf16238d99387887c0d22df205f04ffb2))

# [8.148.0](https://github.com/informatievlaanderen/association-registry/compare/v8.147.0...v8.148.0) (2024-09-17)


### Features

* or-2402 set size limit to total count of facets on publiek zoeken ([c8cf621](https://github.com/informatievlaanderen/association-registry/commit/c8cf621c9d568f797e2ba63237d525af086089ed))

# [8.147.0](https://github.com/informatievlaanderen/association-registry/compare/v8.146.6...v8.147.0) (2024-09-17)


### Features

* or-2403 improve magda exceptions ([ec756a0](https://github.com/informatievlaanderen/association-registry/commit/ec756a0cc302a3656c07560e3a1ab1acd8acb1d5))

## [8.146.6](https://github.com/informatievlaanderen/association-registry/compare/v8.146.5...v8.146.6) (2024-09-17)


### Bug Fixes

* or-2412 remove dubbel registreer records for powerbi export historiek ([8307a2c](https://github.com/informatievlaanderen/association-registry/commit/8307a2c4cec43392f8b7270fc801d0a89b464c1a))
* or-2413 export PowerBi historiek should contain localized date stamp ([043647c](https://github.com/informatievlaanderen/association-registry/commit/043647c0171dd33952158c4dd06e8c49d2575710))

## [8.146.5](https://github.com/informatievlaanderen/association-registry/compare/v8.146.4...v8.146.5) (2024-09-12)


### Bug Fixes

* or-2409 adopt gemeentenaam from postnaam when component is null ([ada8fe4](https://github.com/informatievlaanderen/association-registry/commit/ada8fe404662022f7250f43f673327a246e3afa0))
* or-2411 add AdresHeeftGeenVerschillenMetAdressenregister for LocatieZonderAdresMatchProjections ([58f1ddb](https://github.com/informatievlaanderen/association-registry/commit/58f1ddbca27cffccea5ce1cd697c5be1a2b5e6a8))
* or-2411 move AdresHeeftGeenVerschillenMetAdressenregister to adresmatch ([51a5ea7](https://github.com/informatievlaanderen/association-registry/commit/51a5ea772a2c730a6bbfe9ba7a9b382cf2406761))

## [8.146.4](https://github.com/informatievlaanderen/association-registry/compare/v8.146.3...v8.146.4) (2024-09-11)


### Bug Fixes

* or-2273 incorrect formatter for telephone number ([00796f9](https://github.com/informatievlaanderen/association-registry/commit/00796f96511ecddc05be7f55b6a062a5b3d9462a))
* or-2403 remove logging for registreer inschrijving ([e0e0178](https://github.com/informatievlaanderen/association-registry/commit/e0e01787fd5383956348e55a905c0ddc92cf8806))
* or-2404 remove dead letter queue name in the dead leteer configuration ([11fd5e2](https://github.com/informatievlaanderen/association-registry/commit/11fd5e21209bfc9c682e6f0bbb9a4d62d001ae0e))

## [8.146.3](https://github.com/informatievlaanderen/association-registry/compare/v8.146.2...v8.146.3) (2024-09-11)


### Bug Fixes

* or-2403 add try catch for deserializing xml registreer vereniging ([c736e48](https://github.com/informatievlaanderen/association-registry/commit/c736e48ecb4bce8c9db9075b672071f9a780f8c7))
* or-2403 logging xml for registreer inschrijving ([3373849](https://github.com/informatievlaanderen/association-registry/commit/3373849e257cb53057cd05da6e6e56cdcbf69775))

## [8.146.2](https://github.com/informatievlaanderen/association-registry/compare/v8.146.1...v8.146.2) (2024-09-11)


### Bug Fixes

* or-2403 add extra logging registreer inschrijving ([45617ec](https://github.com/informatievlaanderen/association-registry/commit/45617ec97aee87abea697aef5fedf59b7fcbe6dc))

## [8.146.1](https://github.com/informatievlaanderen/association-registry/compare/v8.146.0...v8.146.1) (2024-09-11)


### Bug Fixes

* or-2403 add logging for registreer inschrijving magda ([1f8b2ec](https://github.com/informatievlaanderen/association-registry/commit/1f8b2ecd4bf8c20c0dcf0c9982f273243dbbb974))

# [8.146.0](https://github.com/informatievlaanderen/association-registry/compare/v8.145.1...v8.146.0) (2024-09-09)


### Bug Fixes

* or-2248 correct output for detail get all ([c2ec004](https://github.com/informatievlaanderen/association-registry/commit/c2ec004172fd7d2ac0126cbd7ae15dbc18501255))
* or-2248 flush the writer for public detail all ([3c1b201](https://github.com/informatievlaanderen/association-registry/commit/3c1b201849d5eaac54fcff42c1b8c346e9004d42))


### Features

* or-2248 add controller get all publiek detail ([3cca6d8](https://github.com/informatievlaanderen/association-registry/commit/3cca6d874434189b504509c2ece2adc4ec6f57cd))
* or-2248 remove System.Text.Json serializer from detail get all and use streamwriter with Newtonsoft ([ff5d15f](https://github.com/informatievlaanderen/association-registry/commit/ff5d15fddbb72ecc109414bda375e24971d469d7))

## [8.145.1](https://github.com/informatievlaanderen/association-registry/compare/v8.145.0...v8.145.1) (2024-09-07)


### Bug Fixes

* or-1721 inject array of exporters for power bi export ([f8d811c](https://github.com/informatievlaanderen/association-registry/commit/f8d811c8b8e65aa0b118c42e10fcdd52e0e5a4fb))

# [8.145.0](https://github.com/informatievlaanderen/association-registry/compare/v8.144.1...v8.145.0) (2024-09-05)


### Bug Fixes

* or-2354 add historiek for each event type in powerbi export ([24d49e4](https://github.com/informatievlaanderen/association-registry/commit/24d49e4829cd2d5b4348bc5de25f5558cfcf3d35))


### Features

* or-1721 add historiek metadata for power bi export ([4263373](https://github.com/informatievlaanderen/association-registry/commit/426337302b00c45ad925dd0f4204fe91f9a2975d))
* or-2354 add historiek exporter ([c643d7c](https://github.com/informatievlaanderen/association-registry/commit/c643d7cd1a9e46507406835960db1ce79912e47f))
* or-2354 add historiek in powerbi export projection ([25e7668](https://github.com/informatievlaanderen/association-registry/commit/25e7668807bec49129a0b27b51aebf598c6a4b7b))

## [8.144.1](https://github.com/informatievlaanderen/association-registry/compare/v8.144.0...v8.144.1) (2024-09-05)


### Bug Fixes

* or-2395 add handle for VerenigingWerdVerwijderd inside powerbi export projection ([c2c9be3](https://github.com/informatievlaanderen/association-registry/commit/c2c9be3dc730424a1e968a10a82d86c39884f782))

# [8.144.0](https://github.com/informatievlaanderen/association-registry/compare/v8.143.1...v8.144.0) (2024-09-04)


### Features

* or-2354 use less memory for power bi export ([97ef8c2](https://github.com/informatievlaanderen/association-registry/commit/97ef8c20dc13c52bfd779bf54addce9e3187f0ed))

## [8.143.1](https://github.com/informatievlaanderen/association-registry/compare/v8.143.0...v8.143.1) (2024-09-04)


### Bug Fixes

* or-2389 fix locatie record null ref for power bi export ([48b8f6f](https://github.com/informatievlaanderen/association-registry/commit/48b8f6f8780997df7962dfcb67f27dc2ab48824b))

# [8.143.0](https://github.com/informatievlaanderen/association-registry/compare/v8.142.0...v8.143.0) (2024-09-04)


### Features

* or-2390 add contactgegeven for power bi export ([e7b3041](https://github.com/informatievlaanderen/association-registry/commit/e7b3041adc9e0fb5f2e206c7f94858424131d95b))

# [8.142.0](https://github.com/informatievlaanderen/association-registry/compare/v8.141.0...v8.142.0) (2024-09-03)


### Features

* or-2366 add aantal vertegenwoordigers to basisgegevens power bi export ([06b5f39](https://github.com/informatievlaanderen/association-registry/commit/06b5f39a8e805078bac67ac40788f4ddef973a25))
* or-2389 add locaties for power bi export ([edf0254](https://github.com/informatievlaanderen/association-registry/commit/edf0254a8513fd044b017cd06c5151889cd87ed2))

# [8.141.0](https://github.com/informatievlaanderen/association-registry/compare/v8.140.1...v8.141.0) (2024-09-03)


### Features

* or-2366 add basisgegevens for powerbi export ([24c8065](https://github.com/informatievlaanderen/association-registry/commit/24c8065252128b234431a42032a7dbfc74109779))

## [8.140.1](https://github.com/informatievlaanderen/association-registry/compare/v8.140.0...v8.140.1) (2024-09-03)


### Bug Fixes

* or-2388 beschrijving is always relevant when comparing contactgegevens ([4bcb7c9](https://github.com/informatievlaanderen/association-registry/commit/4bcb7c9771328db9a9f49a9f31e5844060564b1d))

# [8.140.0](https://github.com/informatievlaanderen/association-registry/compare/v8.139.3...v8.140.0) (2024-09-03)


### Features

* or-2354 stop powerbi application and cleanup demo ([240caff](https://github.com/informatievlaanderen/association-registry/commit/240caff32a191d0091c588aae62565ee5bccb41f))

## [8.139.3](https://github.com/informatievlaanderen/association-registry/compare/v8.139.2...v8.139.3) (2024-09-02)


### Bug Fixes

* await admin rebuilds ([6c84f70](https://github.com/informatievlaanderen/association-registry/commit/6c84f70dbe53195110667d52ab6d13d8381eb416))

## [8.139.2](https://github.com/informatievlaanderen/association-registry/compare/v8.139.1...v8.139.2) (2024-09-02)


### Bug Fixes

* flaky test ([4e6ae5b](https://github.com/informatievlaanderen/association-registry/commit/4e6ae5bfee5c28f49f169fd3c048c1df04b5e14f))
* or-2386 use cancelationtoken.none for initial adresmatch ([8ee62dd](https://github.com/informatievlaanderen/association-registry/commit/8ee62dd1853538ce843dbd80ecac9c6725b4c59a))
* or-2387 components need to be different per address with different locations ([d85ae09](https://github.com/informatievlaanderen/association-registry/commit/d85ae0949a7e13bb3934751cc7e9422c7276e0f5))
* return empty collection when grarclient returns data without addresscomponents" ([bfed94f](https://github.com/informatievlaanderen/association-registry/commit/bfed94f743cbdc600707c403f81f8d5fba025bbb))

## [8.139.1](https://github.com/informatievlaanderen/association-registry/compare/v8.139.0...v8.139.1) (2024-08-29)


### Bug Fixes

* or-2354 add logging + fix csv name ([fcbec86](https://github.com/informatievlaanderen/association-registry/commit/fcbec863d2fa228418141742ce445f12050e532a))

# [8.139.0](https://github.com/informatievlaanderen/association-registry/compare/v8.138.0...v8.139.0) (2024-08-28)


### Bug Fixes

* add retry policy on Task Canceled for initial AdresMatch ([743be33](https://github.com/informatievlaanderen/association-registry/commit/743be33e8c3ed0cd1adf65b1b1f0450b950cad4b))
* take locatie type into account for handling doubles in adresmatch ([721a692](https://github.com/informatievlaanderen/association-registry/commit/721a692429ef05a92c3498951aca5fa430a79fe1))


### Features

* or-2354 add demo flag for power bi export ([7d93cf4](https://github.com/informatievlaanderen/association-registry/commit/7d93cf4e25102f47837a3e16635710f5cd3b4804))

# [8.138.0](https://github.com/informatievlaanderen/association-registry/compare/v8.137.0...v8.138.0) (2024-08-27)


### Bug Fixes

* or-2379 disable regen marten for powerbi export ([f6237a0](https://github.com/informatievlaanderen/association-registry/commit/f6237a0869b9884e183352e43ec81761ad4bd60e))


### Features

* or-2379 add scheduled task PowerBiExport ([0e95af6](https://github.com/informatievlaanderen/association-registry/commit/0e95af6ab5d8a80f1c15d4d93e968b0ebd3b0e44))

# [8.137.0](https://github.com/informatievlaanderen/association-registry/compare/v8.136.0...v8.137.0) (2024-08-26)


### Bug Fixes

* or-2355 setup numeric revisions for powerbi export doc ([31095c0](https://github.com/informatievlaanderen/association-registry/commit/31095c05630711223fd89f00c757e0a693358ab5))
* or-2356 enable rebuild for powerbi export projection ([3c97652](https://github.com/informatievlaanderen/association-registry/commit/3c976524b6965f11b6db3779b3aac25a4756c70a))


### Features

* or-2354 add hoofdactiviteiten powerbi projection ([54ed8cf](https://github.com/informatievlaanderen/association-registry/commit/54ed8cf7d00a10ed8663a2f00e4118ae1646364f))

# [8.136.0](https://github.com/informatievlaanderen/association-registry/compare/v8.135.3...v8.136.0) (2024-08-26)


### Bug Fixes

* hotfix pipeline add adressensync ([3a7041b](https://github.com/informatievlaanderen/association-registry/commit/3a7041bb92da929cdcbc84cc083b1304edbbf7ab))
* or-2189 change order of error messages delete vertegenwoordiger ([664ac91](https://github.com/informatievlaanderen/association-registry/commit/664ac91a44a8df47c5eb534a6d625a3d0a79275b))
* or-2313 embedded resources text template ([63ac4fb](https://github.com/informatievlaanderen/association-registry/commit/63ac4fb7fa925bca4a9416976bb2228c10408bed))
* or-2313 embedded resources text template ([65d671d](https://github.com/informatievlaanderen/association-registry/commit/65d671d094628f0bc5564021a4bb530f4636aa21))


### Features

* or-2190 last locatie cannot be deleted ([ce1730d](https://github.com/informatievlaanderen/association-registry/commit/ce1730d0663b42d50f6118f4188411da62dc849e))
* or-2273  check on duplicate phone when adding a feitelijke vereniging ([a5de5c8](https://github.com/informatievlaanderen/association-registry/commit/a5de5c8fbd93e92e3b65628cfee629c58d3de12b))
* or-2273  check on duplicate phone when wijzig contactgegeven ([d1c6905](https://github.com/informatievlaanderen/association-registry/commit/d1c6905fac7ba1a039484f7e0e9eba87d8a4fcb1))
* or-2273 add phone number validation for contactgegeven ([9e60309](https://github.com/informatievlaanderen/association-registry/commit/9e6030959664953ddb012236b4f39c40c516c73a))
* or-2273 check on duplicate phone when adding contactgegeven ([7aa59ea](https://github.com/informatievlaanderen/association-registry/commit/7aa59ea85c638560e03a1ecfca22c5b1717ea773))

## [8.135.3](https://github.com/informatievlaanderen/association-registry/compare/v8.135.2...v8.135.3) (2024-08-22)


### Bug Fixes

* recreate public search indices before rebuilding ([234a3cc](https://github.com/informatievlaanderen/association-registry/commit/234a3cc0de60a39262090610197bf6f234564376))

## [8.135.2](https://github.com/informatievlaanderen/association-registry/compare/v8.135.1...v8.135.2) (2024-08-22)


### Bug Fixes

* or-2378 listen to locatiewerdgewijzigd event for locatiezonderadresmatch projection ([b67bb5d](https://github.com/informatievlaanderen/association-registry/commit/b67bb5da030aea612fd2df13f7e84e5cf78c1060))

## [8.135.1](https://github.com/informatievlaanderen/association-registry/compare/v8.135.0...v8.135.1) (2024-08-22)


### Bug Fixes

* or-2313 add resources ([5ddf34e](https://github.com/informatievlaanderen/association-registry/commit/5ddf34e87bffe9d62758154d84e441eb681fca74))
* or-2313 namespace adjustments after refactor ([7ef0b75](https://github.com/informatievlaanderen/association-registry/commit/7ef0b752b0f71b11d4db729aecfa56a72e7409d7))
* or-2313 namespace cleanup and reformat ([5dd93d2](https://github.com/informatievlaanderen/association-registry/commit/5dd93d25228c013df98e081672fd4df215f9330c))
* or-2313 run wiremock for test on github premerge actions ([aa229ec](https://github.com/informatievlaanderen/association-registry/commit/aa229ec472aabb2b3687351e168ef16709e33811))
* or-2313 update projections folder structure ([0e8f845](https://github.com/informatievlaanderen/association-registry/commit/0e8f845af674c0369c8296e2bc9c69b6d71d1649))


### Reverts

* Revert "fix: or-2313 namespace adjustments after refactor" ([26793db](https://github.com/informatievlaanderen/association-registry/commit/26793db060fc0e2c750f3a92fa355234988f5a94))

# [8.135.0](https://github.com/informatievlaanderen/association-registry/compare/v8.134.0...v8.135.0) (2024-08-22)


### Features

* or-2189 laatste vertegenwoordiger mag niet verwijderd worden ([ecd7f3c](https://github.com/informatievlaanderen/association-registry/commit/ecd7f3c0d1e29731b3bf3c0587824cbbce191126))

# [8.134.0](https://github.com/informatievlaanderen/association-registry/compare/v8.133.6...v8.134.0) (2024-08-21)


### Features

* or-2188 dont empty hoofdactiviteitenVerenigingsloket on patch fv ([979e70c](https://github.com/informatievlaanderen/association-registry/commit/979e70c504bbc6af2b4cb804459b9a6ee62a40a4))
* or-2188 dont empty hoofdactiviteitenVerenigingsloket on patch kbo ([eeddbd0](https://github.com/informatievlaanderen/association-registry/commit/eeddbd022ba10b5332409c91c03d8ef119651fc5))

## [8.133.6](https://github.com/informatievlaanderen/association-registry/compare/v8.133.5...v8.133.6) (2024-08-19)

## [8.133.5](https://github.com/informatievlaanderen/association-registry/compare/v8.133.4...v8.133.5) (2024-08-13)


### Bug Fixes

* or-2348 clear all pending changes ([a094e7e](https://github.com/informatievlaanderen/association-registry/commit/a094e7e48eb46b78406bb2ad105ccc1121db7a70))

## [8.133.4](https://github.com/informatievlaanderen/association-registry/compare/v8.133.3...v8.133.4) (2024-08-12)


### Bug Fixes

* or-2317 perform GeefOnderneming first and only after perform RegistreerInschrijving ([67d0d57](https://github.com/informatievlaanderen/association-registry/commit/67d0d571137d0b93e480d0a1fcad9c11d55a864d))

## [8.133.3](https://github.com/informatievlaanderen/association-registry/compare/v8.133.2...v8.133.3) (2024-08-12)


### Bug Fixes

* or-2347 update documentation which has incorrect casing for header parameter ([d7153c9](https://github.com/informatievlaanderen/association-registry/commit/d7153c931534cb7c08426ad09249d4714319cc28))

## [8.133.2](https://github.com/informatievlaanderen/association-registry/compare/v8.133.1...v8.133.2) (2024-08-09)


### Bug Fixes

* or-2342 removed mixed use of elasticsearch options section ([477240e](https://github.com/informatievlaanderen/association-registry/commit/477240ee1170d2b09992514e33370de5866e8ac5))

## [8.133.1](https://github.com/informatievlaanderen/association-registry/compare/v8.133.0...v8.133.1) (2024-08-08)


### Bug Fixes

* or-2340 mutatiedienst parameters should be greater than instead of greater than or equal ([eb2ce74](https://github.com/informatievlaanderen/association-registry/commit/eb2ce74a8ccff512f95c0a02f7deb557e2cedf85))

# [8.133.0](https://github.com/informatievlaanderen/association-registry/compare/v8.132.0...v8.133.0) (2024-08-07)


### Bug Fixes

* or-2311 add PublicApiFixture ([da73884](https://github.com/informatievlaanderen/association-registry/commit/da73884ca8abd5deb7f1e0a15f08664a5ecba93f))
* or-2311 introduce first Given end2end test ([990b160](https://github.com/informatievlaanderen/association-registry/commit/990b1609cb17cde362fac521d7341b97d22f5fa6))
* or-2311 make ES use less memory ([48b3742](https://github.com/informatievlaanderen/association-registry/commit/48b37426bdcd70f5479dbd0d1dd709fafe57659e))


### Features

* or-2311 add wijzig locatie e2e tests ([ddde4f9](https://github.com/informatievlaanderen/association-registry/commit/ddde4f9759c0cba43dffa9b0dad449299fa6451f))

# [8.132.0](https://github.com/informatievlaanderen/association-registry/compare/v8.131.3...v8.132.0) (2024-08-07)


### Features

* or-2339 dont throw exception for adresmatch when vereniging is verwijderd ([09a7971](https://github.com/informatievlaanderen/association-registry/commit/09a79717755a925109283d411eb0e42aa67148ed))

## [8.131.3](https://github.com/informatievlaanderen/association-registry/compare/v8.131.2...v8.131.3) (2024-08-05)


### Reverts

* Revert "fix: check creation of indices" ([784d1e1](https://github.com/informatievlaanderen/association-registry/commit/784d1e12692d813578ca61ee3645286622112848))

## [8.131.2](https://github.com/informatievlaanderen/association-registry/compare/v8.131.1...v8.131.2) (2024-08-05)


### Bug Fixes

* check creation of indices ([910c45c](https://github.com/informatievlaanderen/association-registry/commit/910c45cf24b52559e59821dbf40520a8c23c08f3))
* or-2221 don't use revision for public seq doc ([c9a7688](https://github.com/informatievlaanderen/association-registry/commit/c9a76881dca521c398134eae0458f13b7c7b27e4))

## [8.131.1](https://github.com/informatievlaanderen/association-registry/compare/v8.131.0...v8.131.1) (2024-08-05)


### Bug Fixes

* or-2338 fetch events stream for version and sequence ([24386ef](https://github.com/informatievlaanderen/association-registry/commit/24386efbd8dbcc7ff0f6ab94071ee36e8ddfe66f))

# [8.131.0](https://github.com/informatievlaanderen/association-registry/compare/v8.130.3...v8.131.0) (2024-08-05)


### Bug Fixes

* or-2338 use numeric revisions for sequence documents ([89d5848](https://github.com/informatievlaanderen/association-registry/commit/89d5848324570ac599a3bc045ec2f30b94a08d9c))


### Features

* or-2263 add api documentation for locatie & contactgegeven ([80b195a](https://github.com/informatievlaanderen/association-registry/commit/80b195a2ea9942eed367d3c9667adeba3896e02a))

## [8.130.3](https://github.com/informatievlaanderen/association-registry/compare/v8.130.2...v8.130.3) (2024-08-05)


### Bug Fixes

* or-2337 rollback marten and log if sequence is erroneous ([7e09fe8](https://github.com/informatievlaanderen/association-registry/commit/7e09fe8e6ca45da52bd13b95f1e876e397326923))

## [8.130.2](https://github.com/informatievlaanderen/association-registry/compare/v8.130.1...v8.130.2) (2024-08-01)


### Bug Fixes

* or-2291 only use quickadd in production mode ([a2892ae](https://github.com/informatievlaanderen/association-registry/commit/a2892ae9cccf34bb95ce40df25c01984d8437a4a))

## [8.130.1](https://github.com/informatievlaanderen/association-registry/compare/v8.130.0...v8.130.1) (2024-08-01)


### Bug Fixes

* or-2242 make uitgeschreven boolean nullable ([2e30005](https://github.com/informatievlaanderen/association-registry/commit/2e300053074553afd3e1448f617084f4cf7b57f3))

# [8.130.0](https://github.com/informatievlaanderen/association-registry/compare/v8.129.3...v8.130.0) (2024-08-01)


### Bug Fixes

* or-2263 add validation for maximum length for locatie and contactgegevens ([ca8b457](https://github.com/informatievlaanderen/association-registry/commit/ca8b45765b1d3929d674ebd73b12399b317f4bdd))
* or-2263 provide correct customizations and fix validators ([b5e5cf2](https://github.com/informatievlaanderen/association-registry/commit/b5e5cf2ba4d46e279e0eda54541a4da1b0dd0a18))
* or-2263 remove non-html requirement and clean up ([5b1d81e](https://github.com/informatievlaanderen/association-registry/commit/5b1d81eca2888aa7db8a1a35534c83f4021df81a))
* or-2263 validation for maximum length locatienaam and contactgegeven beschrijving ([afb4842](https://github.com/informatievlaanderen/association-registry/commit/afb48424d076c48a28a75e90099c6bb5c6fa0563))


### Features

* or-2263 maximum length for locatienaam and contactgegevenbeschrijving ([6226869](https://github.com/informatievlaanderen/association-registry/commit/62268697ae9510cb7b359e09dd63ae57f8cd89a3))

## [8.129.3](https://github.com/informatievlaanderen/association-registry/compare/v8.129.2...v8.129.3) (2024-08-01)


### Bug Fixes

* or-2255 inline sha ([85c20a5](https://github.com/informatievlaanderen/association-registry/commit/85c20a57dcdc4a5d5b0174b5e1379843f2a6dbd2))

## [8.129.2](https://github.com/informatievlaanderen/association-registry/compare/v8.129.1...v8.129.2) (2024-07-29)


### Bug Fixes

* or-2305 fix documentation page acm api ([502595c](https://github.com/informatievlaanderen/association-registry/commit/502595cd96c447bfe0f380b7e15af64af56f69b7))

## [8.129.1](https://github.com/informatievlaanderen/association-registry/compare/v8.129.0...v8.129.1) (2024-07-29)


### Bug Fixes

* or-2331 cleanup obsolete code ([4771b92](https://github.com/informatievlaanderen/association-registry/commit/4771b9219080748d39aab5cfbafb09296fb3143e))
* or-2331 use correct method for duplicate detection index recreation ([9254985](https://github.com/informatievlaanderen/association-registry/commit/92549852f626a7370dfc3fe39d6d3e9a003ceecb))

# [8.129.0](https://github.com/informatievlaanderen/association-registry/compare/v8.128.1...v8.129.0) (2024-07-26)


### Features

* or-2305 add field corresponderende vcodes to acm api ([3853275](https://github.com/informatievlaanderen/association-registry/commit/385327588317bd6e7f3ec80f4bb175156afeec27))
* or-2305 add field corresponderende vcodes to beheer detail ([601250c](https://github.com/informatievlaanderen/association-registry/commit/601250c67477959c09a9537ba0bee6bc966d0649))
* or-2305 add field corresponderende vcodes to beheer zoek ([bc19c8c](https://github.com/informatievlaanderen/association-registry/commit/bc19c8c7d103b717a1a85d96ae92c85225827164))

## [8.128.1](https://github.com/informatievlaanderen/association-registry/compare/v8.128.0...v8.128.1) (2024-07-26)


### Bug Fixes

* or-2159 remove doc when id is null for LocatiesZonderAdresMatchProjection ([b2b3c5e](https://github.com/informatievlaanderen/association-registry/commit/b2b3c5e08fd0d042ac6703f253dec100faaaabb4))

# [8.128.0](https://github.com/informatievlaanderen/association-registry/compare/v8.127.0...v8.128.0) (2024-07-26)


### Features

* or-2202 add verenigingstype to acm api ([0087441](https://github.com/informatievlaanderen/association-registry/commit/0087441e5f4502f4b13345d067775f89aa654cba))

# [8.127.0](https://github.com/informatievlaanderen/association-registry/compare/v8.126.0...v8.127.0) (2024-07-26)


### Features

* or-2159 fix null values in locatieszonderadresmatch projections ([1d779d0](https://github.com/informatievlaanderen/association-registry/commit/1d779d0fe23aa4af353814d7f72a52f606b47510))

# [8.126.0](https://github.com/informatievlaanderen/association-registry/compare/v8.125.0...v8.126.0) (2024-07-25)


### Features

* or-2159 add api key to grarclient ([b6840a8](https://github.com/informatievlaanderen/association-registry/commit/b6840a8c5cfb1dc778b8d7013a213dc54231ed48))

# [8.125.0](https://github.com/informatievlaanderen/association-registry/compare/v8.124.0...v8.125.0) (2024-07-25)


### Features

* or-2159 add logging for adresmatchcontroller ([93402d4](https://github.com/informatievlaanderen/association-registry/commit/93402d46783ecb33390cf5c98fcac06955b02e5c))

# [8.124.0](https://github.com/informatievlaanderen/association-registry/compare/v8.123.1...v8.124.0) (2024-07-25)


### Bug Fixes

* or-2326 dont add locatie zonder adresmatch when grar returns 400 ([3cc3bf8](https://github.com/informatievlaanderen/association-registry/commit/3cc3bf886df173ec5fedf45eab676734b8f4a398))


### Features

* or-2173 add vertegenwoordigerId to acm api projection ([1d66947](https://github.com/informatievlaanderen/association-registry/commit/1d66947936fb8e8486a0feb7aced799773f44e7a))

## [8.123.1](https://github.com/informatievlaanderen/association-registry/compare/v8.123.0...v8.123.1) (2024-07-24)


### Bug Fixes

* update projection rebuild method to not wait for response ([ae487df](https://github.com/informatievlaanderen/association-registry/commit/ae487df0036c620ce32589da3b530cfe8d8142ab))

# [8.123.0](https://github.com/informatievlaanderen/association-registry/compare/v8.122.0...v8.123.0) (2024-07-24)


### Bug Fixes

* or-2159 dont save locatie when address is null for initial address match ([af814a0](https://github.com/informatievlaanderen/association-registry/commit/af814a07c5ddb3fc3f5f22b67f6a830d26bdcb92))
* or-2221 use equal and greater than instead of greater than for mutatiedienst ([3bc5d75](https://github.com/informatievlaanderen/association-registry/commit/3bc5d75fa0f79a9b91d68a2e21106e460c7d5812))
* or-2322 remove unused variable assignment ([d45a45d](https://github.com/informatievlaanderen/association-registry/commit/d45a45d64a84c5a4818c508bf1e642c7cb5c4ee5))


### Features

* or-2322 exception thrown when address is empty with address match ([fa390c2](https://github.com/informatievlaanderen/association-registry/commit/fa390c2528fcdc1984858d20ce865bf9f0aa6a05))

# [8.122.0](https://github.com/informatievlaanderen/association-registry/compare/v8.121.2...v8.122.0) (2024-07-24)


### Features

* or-2221 get vcodes with sequence for mutatiedienst ([d7c4b2c](https://github.com/informatievlaanderen/association-registry/commit/d7c4b2c3b9860898a6acc28d86985693c7286915))
* or-2221 implement mutatiedienst which allows GI to continue from specified sequence ([36b6d5f](https://github.com/informatievlaanderen/association-registry/commit/36b6d5f34616e067d7fa745d7f7f25ad1050dc7f))

## [8.121.2](https://github.com/informatievlaanderen/association-registry/compare/v8.121.1...v8.121.2) (2024-07-23)


### Bug Fixes

* or-2159 LocatieZonderAdresMatchDocument insert document to store to fix duplicate key violation ([2593b15](https://github.com/informatievlaanderen/association-registry/commit/2593b15345eda8606619079973378e6590856635))

## [8.121.1](https://github.com/informatievlaanderen/association-registry/compare/v8.121.0...v8.121.1) (2024-07-23)


### Bug Fixes

* or-2159 fixture should always use GeneratedCodeMode dynamic ([5775210](https://github.com/informatievlaanderen/association-registry/commit/57752109472c2642a69a271d6b8d8a288652a3cf))
* or-2159 flaky tests due to not setting the location id ([68fb2ff](https://github.com/informatievlaanderen/association-registry/commit/68fb2fff682eee043b8b94165d87a087ca045448))

# [8.121.0](https://github.com/informatievlaanderen/association-registry/compare/v8.120.0...v8.121.0) (2024-07-22)


### Features

* or-2309 update github workflows to deploy scheduled task on stg & prd ([e5b904e](https://github.com/informatievlaanderen/association-registry/commit/e5b904e72ee8f59367a733ecb980cea359e23d14))

# [8.120.0](https://github.com/informatievlaanderen/association-registry/compare/v8.119.1...v8.120.0) (2024-07-19)


### Features

* or-2239 refactor elastic update adres query ([d5a955d](https://github.com/informatievlaanderen/association-registry/commit/d5a955d7c9f623416e4c0c25f94282ed1fbd745d))

## [8.119.1](https://github.com/informatievlaanderen/association-registry/compare/v8.119.0...v8.119.1) (2024-07-18)


### Bug Fixes

* or-2308 return 400 status code for all external address registry 4xx responses ([0d65665](https://github.com/informatievlaanderen/association-registry/commit/0d656657d19c044c4e44297958562d00c06ef537))

# [8.119.0](https://github.com/informatievlaanderen/association-registry/compare/v8.118.0...v8.119.0) (2024-07-18)


### Features

* nuget package setup contained missing library errors ([c2b10ac](https://github.com/informatievlaanderen/association-registry/commit/c2b10ac9d68a88e32d10b29eb5989aae18e9adbd))

# [8.118.0](https://github.com/informatievlaanderen/association-registry/compare/v8.117.0...v8.118.0) (2024-07-16)


### Features

* or-2159 one time adresmatch adresses without adresid ([fe98a30](https://github.com/informatievlaanderen/association-registry/commit/fe98a301b9b07ae3494e4be67ae639f72987ffdf))


### Reverts

* Revert "fix: OR-2291 add rewind functionality" ([ad217ee](https://github.com/informatievlaanderen/association-registry/commit/ad217ee889fe2ed504025ea506143e2b55d3c4a8))

# [8.117.0](https://github.com/informatievlaanderen/association-registry/compare/v8.116.0...v8.117.0) (2024-07-16)


### Features

* or-1428 check for duplicate locatie after synchronisatie adres ([3941f0e](https://github.com/informatievlaanderen/association-registry/commit/3941f0ed5e02b788ee28d36c319ca774f2738483))

# [8.116.0](https://github.com/informatievlaanderen/association-registry/compare/v8.115.2...v8.116.0) (2024-07-16)


### Features

* or-1428 return better message ([4f2eedf](https://github.com/informatievlaanderen/association-registry/commit/4f2eedf9bdb39f38fbb34f61dad315bdfe2291ed))
* or-1428 use addressregistry to enrich location address ([44c9d0e](https://github.com/informatievlaanderen/association-registry/commit/44c9d0ed91c5679efa65dd79616615e04310a300))

## [8.115.2](https://github.com/informatievlaanderen/association-registry/compare/v8.115.1...v8.115.2) (2024-07-15)


### Bug Fixes

* OR-2291 add resiliency, do skip events on failure ([f00aee7](https://github.com/informatievlaanderen/association-registry/commit/f00aee7f630f77e027493d8f1ed045f6675f5f86))
* OR-2291 add rewind functionality ([b4b2dd7](https://github.com/informatievlaanderen/association-registry/commit/b4b2dd7fc5b69309c400417f122ea28507bf67c1))

## [8.115.1](https://github.com/informatievlaanderen/association-registry/compare/v8.115.0...v8.115.1) (2024-07-15)


### Bug Fixes

* or-1822 allow both adres and adres id be null on wijziglocatie ([d345f22](https://github.com/informatievlaanderen/association-registry/commit/d345f2242b1c499468ac483bbc19c5d1f34e0472))

# [8.115.0](https://github.com/informatievlaanderen/association-registry/compare/v8.114.1...v8.115.0) (2024-07-15)


### Features

* or-1822 update validators to allow either Adres or AdresId ([3d4a30b](https://github.com/informatievlaanderen/association-registry/commit/3d4a30b3357573253888f7c278108b444f961d57))

## [8.114.1](https://github.com/informatievlaanderen/association-registry/compare/v8.114.0...v8.114.1) (2024-07-12)


### Reverts

* Revert "fix: OR-2291 rework rebuilding" ([203bea3](https://github.com/informatievlaanderen/association-registry/commit/203bea3b6cf008ece1abf9d97ded74cdf2a7880a))

# [8.114.0](https://github.com/informatievlaanderen/association-registry/compare/v8.113.10...v8.114.0) (2024-07-12)


### Features

* minimal output for projection shard status ([a2957bd](https://github.com/informatievlaanderen/association-registry/commit/a2957bd953465d7cd6e00be582f9c156e8957f14))

## [8.113.10](https://github.com/informatievlaanderen/association-registry/compare/v8.113.9...v8.113.10) (2024-07-12)


### Bug Fixes

* OR-2291 rework rebuilding ([beb6065](https://github.com/informatievlaanderen/association-registry/commit/beb60653c366889c1cda30a8dce4b0d662a7edc3))

## [8.113.9](https://github.com/informatievlaanderen/association-registry/compare/v8.113.8...v8.113.9) (2024-07-12)


### Bug Fixes

* OR-2291 increase stale seq treshold for public api ([c64d13f](https://github.com/informatievlaanderen/association-registry/commit/c64d13f2e6ddea51220a64a0389eb0aa400d2e86))

## [8.113.8](https://github.com/informatievlaanderen/association-registry/compare/v8.113.7...v8.113.8) (2024-07-11)


### Bug Fixes

* OR-2291 update Marten.Commandline ([a73a48b](https://github.com/informatievlaanderen/association-registry/commit/a73a48bdc8effddec63e3da54708c8acb888ccce))

## [8.113.7](https://github.com/informatievlaanderen/association-registry/compare/v8.113.6...v8.113.7) (2024-07-11)


### Bug Fixes

* OR-2291 update Marten ([644eb59](https://github.com/informatievlaanderen/association-registry/commit/644eb59b1ab0856b1398d326c5e33453a50ee416))

## [8.113.6](https://github.com/informatievlaanderen/association-registry/compare/v8.113.5...v8.113.6) (2024-07-10)


### Bug Fixes

* or-2291 add rebuild functionality for detail multistream ([fe3bfb5](https://github.com/informatievlaanderen/association-registry/commit/fe3bfb5ded487bef2242c3dd2a16aad63ee3cd7e))

## [8.113.5](https://github.com/informatievlaanderen/association-registry/compare/v8.113.4...v8.113.5) (2024-07-10)


### Bug Fixes

* or-2291 expand multiprojection ([4d9506b](https://github.com/informatievlaanderen/association-registry/commit/4d9506b5c4c5bff1d06d2f0ea48f5ffee982bc2a))

## [8.113.4](https://github.com/informatievlaanderen/association-registry/compare/v8.113.3...v8.113.4) (2024-07-10)


### Bug Fixes

* or-2291 add poc beheer detail multiprojection ([3c442bf](https://github.com/informatievlaanderen/association-registry/commit/3c442bf6e6bcd51b3fccc4facb3863d8b6e84b89))

## [8.113.3](https://github.com/informatievlaanderen/association-registry/compare/v8.113.2...v8.113.3) (2024-07-10)


### Bug Fixes

* OR-2291 track by identity and make non-async ([048923f](https://github.com/informatievlaanderen/association-registry/commit/048923fd31f4dd164d3488751b3224de7c920bdd))

## [8.113.2](https://github.com/informatievlaanderen/association-registry/compare/v8.113.1...v8.113.2) (2024-07-09)


### Bug Fixes

* or-2292 include test projects into build workflow for address sync ([6b73728](https://github.com/informatievlaanderen/association-registry/commit/6b7372836391e723d33d0e16c57a75d67abfd58a))
* or-2292 remove double reference inside csproj file to avoid lock on resources ([a9a2622](https://github.com/informatievlaanderen/association-registry/commit/a9a2622c761c434feb21ce8abbbcd5b7f17aafe3))

## [8.113.1](https://github.com/informatievlaanderen/association-registry/compare/v8.113.0...v8.113.1) (2024-07-09)


### Bug Fixes

* OR-2291 use consistent async and return doc on creation ([e4682e1](https://github.com/informatievlaanderen/association-registry/commit/e4682e161d0a567005b55b7cd40faddc6fa77390))

# [8.113.0](https://github.com/informatievlaanderen/association-registry/compare/v8.112.0...v8.113.0) (2024-07-09)


### Bug Fixes

* add local settings for response base uri ([2a3cc8c](https://github.com/informatievlaanderen/association-registry/commit/2a3cc8ca2b8849d0a9aaa31f0e0e831f2664c0e5))
* or-2254 fix addresssync tests use unique name for schema ([f464172](https://github.com/informatievlaanderen/association-registry/commit/f464172d6203407e81108847e2c15110e53aaa1f))
* or-2254 update appsettings and replace localhost settings ([d3dd9a9](https://github.com/informatievlaanderen/association-registry/commit/d3dd9a9c8941f44be8d409cd26966163149f94bb))
* or-2286 don't try to clear adresId when locatieWerdVerwijderd ([32a4838](https://github.com/informatievlaanderen/association-registry/commit/32a48382c7c14dcce478a00d7260f27f8e213997))
* or-2289 WaitFor Elastic a bit longer and use in more tests ([4195890](https://github.com/informatievlaanderen/association-registry/commit/4195890d78ba52cb2cf4157238008788ef08368c))


### Features

* or-2254 add registratie adres data to adres werd ontkoppeld ([8382f27](https://github.com/informatievlaanderen/association-registry/commit/8382f27afd0e4a520ff3d55267246b413252ebb4))

# [8.112.0](https://github.com/informatievlaanderen/association-registry/compare/v8.111.1...v8.112.0) (2024-07-08)


### Bug Fixes

* or-2208 add hostApplicationLifetime to stop addressSyncApplication and fix marten ([d379a7f](https://github.com/informatievlaanderen/association-registry/commit/d379a7f4f6f900e58c2606ec95a3d9b59bb77611))
* or-2208 add hostApplicationLifetime to stop addressSyncApplication and fix marten ([e06eb8b](https://github.com/informatievlaanderen/association-registry/commit/e06eb8bd5b802244b168feabbd53f483c9f80280))
* or-2208 add setup for grarsync sqs queue ([77f6bb1](https://github.com/informatievlaanderen/association-registry/commit/77f6bb190e61efdae460aa834361a4abca068805))
* or-2208 change graroptions to addresssyncoptions in addresssync ([493825f](https://github.com/informatievlaanderen/association-registry/commit/493825fd6ff5379f83dfdac0c39d1b178174d739))
* or-2208 start instead of run for host ([9d7afd6](https://github.com/informatievlaanderen/association-registry/commit/9d7afd6966a71d8106342d252dff54cffeaf5cd7))


### Features

* or-2208 add AdresWerdOntkoppeldVanAdressenregister when adres is removed from adressenregister ([86acf58](https://github.com/informatievlaanderen/association-registry/commit/86acf584ced1437809412dce150796a329621c51))
* or-2208 add notifier when AddressSyncService crashes ([de772ad](https://github.com/informatievlaanderen/association-registry/commit/de772ad4de010a0ef0de8316afa319c41e38c831))
* or-2208 add notifier when get adres fails ([2393a50](https://github.com/informatievlaanderen/association-registry/commit/2393a503698d247009d102e596de4f1cc6b4b54a))
* or-2208 addressSyncService add null adress to message when grar client returns 410 ([98706ff](https://github.com/informatievlaanderen/association-registry/commit/98706ff91c62ca539d704892f975fd0f5d0818ea))
* or-2208 notify slack when addressSyncServices fails ([b1d39e3](https://github.com/informatievlaanderen/association-registry/commit/b1d39e3073bdd6c806d47ad880385cd10ccc31a4))
* or-2208 read from env specific appsettings ([ae5ba6b](https://github.com/informatievlaanderen/association-registry/commit/ae5ba6b09224f2a7d69141aab4a709a7eacd5830))

## [8.111.1](https://github.com/informatievlaanderen/association-registry/compare/v8.111.0...v8.111.1) (2024-07-04)


### Bug Fixes

* or-2283 add allowed events inside conflict resolver strategy ([59f7c1b](https://github.com/informatievlaanderen/association-registry/commit/59f7c1bb093e410d9b91ec3872fc47c1360422c7))

# [8.111.0](https://github.com/informatievlaanderen/association-registry/compare/v8.110.4...v8.111.0) (2024-07-04)


### Bug Fixes

* or-2276 add AdresWerdOntkoppeldVanAdressenregister inside public projections ([92ebf30](https://github.com/informatievlaanderen/association-registry/commit/92ebf30ca382e19ed31167672a1732a1cbc5fac8))
* or-2276 code style trailing commas added ([cbfcd83](https://github.com/informatievlaanderen/association-registry/commit/cbfcd83fc47b276f447954b186ed18209e44673c))


### Features

* or-2208 implement AdresWerdOntkoppeldUitAdressenregister ([159688c](https://github.com/informatievlaanderen/association-registry/commit/159688c83dc1debad753f8dfb1818c655a30b290))
* or-2276 add AdresWerdOntkoppeldVanAdressenregister inside admin projections ([4f50d86](https://github.com/informatievlaanderen/association-registry/commit/4f50d86f0359e0c925af029b37fcd397f9479fd3))

## [8.110.4](https://github.com/informatievlaanderen/association-registry/compare/v8.110.3...v8.110.4) (2024-07-04)


### Bug Fixes

* or-2208 also catch load errors ([31112a8](https://github.com/informatievlaanderen/association-registry/commit/31112a8792a1b6c768f3804334ea63cfc4366c33))

## [8.110.3](https://github.com/informatievlaanderen/association-registry/compare/v8.110.2...v8.110.3) (2024-07-03)


### Bug Fixes

* or-2208 fix registration grarhttpclient and marten identity ([f1c6a75](https://github.com/informatievlaanderen/association-registry/commit/f1c6a755605efd7cd1c819d14d8e6016dcf6969e))

## [8.110.2](https://github.com/informatievlaanderen/association-registry/compare/v8.110.1...v8.110.2) (2024-07-03)


### Bug Fixes

* or-2208 add logging inside fetcher ([ed824ae](https://github.com/informatievlaanderen/association-registry/commit/ed824ae91b4ca01d6c4d3cabcef6c035ec6b36ff))
* or-2208 add logging inside fetcher ([178801a](https://github.com/informatievlaanderen/association-registry/commit/178801a1888e95a1abf953229cdd2bc2e50afdc4))
* or-2208 dont let marten change db on addressync ([4410e61](https://github.com/informatievlaanderen/association-registry/commit/4410e614b939b46362c3899823ee008d4114ab44))

## [8.110.1](https://github.com/informatievlaanderen/association-registry/compare/v8.110.0...v8.110.1) (2024-07-03)


### Bug Fixes

* or-2208 throw exception when AddressSyncService fails ([5094b3f](https://github.com/informatievlaanderen/association-registry/commit/5094b3fe27d7dc31bbccaa9e28b666bccd967966))

# [8.110.0](https://github.com/informatievlaanderen/association-registry/compare/v8.109.1...v8.110.0) (2024-07-03)


### Features

* or-2208 add logging for AddressSyncService and TeSynchroniserenLocatieAdresMessageHandler ([1bc70d0](https://github.com/informatievlaanderen/association-registry/commit/1bc70d025fc17c5b4cf395aeb368944599db6aa5))

## [8.109.1](https://github.com/informatievlaanderen/association-registry/compare/v8.109.0...v8.109.1) (2024-07-03)


### Bug Fixes

* or-2208 make application start up ([c9436d8](https://github.com/informatievlaanderen/association-registry/commit/c9436d88767d91c00c3dbe1d484772407fbf5e4c))
* or-2208 make sure application doesn't alter db ([7a1163f](https://github.com/informatievlaanderen/association-registry/commit/7a1163fe46aa4ddf94dd0cdbce50edce55020786))
* or-2208 only ask for relevant options ([0264fdd](https://github.com/informatievlaanderen/association-registry/commit/0264fdd592fb85a5e7c3c578432af23f41f74ea8))
* or-2208 update names according to changes in infra ([d237095](https://github.com/informatievlaanderen/association-registry/commit/d23709589609790d93a646a9936b95d5e4463255))

# [8.109.0](https://github.com/informatievlaanderen/association-registry/compare/v8.108.5...v8.109.0) (2024-07-02)


### Bug Fixes

* or-2208 don't pre-gen anything for address sync ([a953901](https://github.com/informatievlaanderen/association-registry/commit/a9539019f1fc30f9044d8892e6967fb1b5e1e4ea))
* or-2208 incorrect init file for Api and AddressSync ([db0bb8c](https://github.com/informatievlaanderen/association-registry/commit/db0bb8c1d10760b3d150725596d44cf4fde45e13))
* or-2208 update adressensync name according to infra ([11d144a](https://github.com/informatievlaanderen/association-registry/commit/11d144a868a50156dde139e713e054f28bd8a7c1))
* or-2208 update names according to changes in infra ([eba1d83](https://github.com/informatievlaanderen/association-registry/commit/eba1d83ff6e7d30395ebf09d2a39ee5fa5c79b29))


### Features

* or-2208 add implement locatie finder and optimise AddressSyncService ([c25c9f7](https://github.com/informatievlaanderen/association-registry/commit/c25c9f7414f0d0ac155334ac0b23e5c34399502b))
* or-2208 rename grar messages and handler + implement te synchroniseren locatie adres ([cb0b35d](https://github.com/informatievlaanderen/association-registry/commit/cb0b35da6cc3cc64f34a1d7bb1427e7c7e9d7bda))
* or-2208 update workflows to included scheduled tasks ([0097489](https://github.com/informatievlaanderen/association-registry/commit/009748982fac8e7a0232b939251f1e25dd33b5ba))

## [8.108.5](https://github.com/informatievlaanderen/association-registry/compare/v8.108.4...v8.108.5) (2024-07-01)


### Bug Fixes

* or-2201 prevent null locatienaam issues by introducing Locatienaam VO ([e3505db](https://github.com/informatievlaanderen/association-registry/commit/e3505dbf4fa1f290f5286a154c60807c3d107b0c))

## [8.108.4](https://github.com/informatievlaanderen/association-registry/compare/v8.108.3...v8.108.4) (2024-07-01)


### Bug Fixes

* or-2251 add longer stale seq threshold ([57376ae](https://github.com/informatievlaanderen/association-registry/commit/57376ae69000f0097d8f3c63eaabc819cd17e9b5))

## [8.108.3](https://github.com/informatievlaanderen/association-registry/compare/v8.108.2...v8.108.3) (2024-07-01)


### Bug Fixes

* or-2258 set name locatie to empty string on create ([4a43a8c](https://github.com/informatievlaanderen/association-registry/commit/4a43a8cbef8d40d55ac092a7ae6b5417f1eaaacb))

## [8.108.2](https://github.com/informatievlaanderen/association-registry/compare/v8.108.1...v8.108.2) (2024-06-28)


### Bug Fixes

* or-2264 check if location names are different and also null or empty ([80b2d8f](https://github.com/informatievlaanderen/association-registry/commit/80b2d8fb0931b43d0dbd2d59314a0979ceeeb597))

## [8.108.1](https://github.com/informatievlaanderen/association-registry/compare/v8.108.0...v8.108.1) (2024-06-28)


### Bug Fixes

* or-2256 add another AdresWerdOvergenomen event for publiek zoek on locatie duplicaat ([f014a21](https://github.com/informatievlaanderen/association-registry/commit/f014a21b49c1cfad615a8cb9434ce46f2cd69972))
* or-2258 check if empty locatie name exist when adding locatie with no name ([74d784f](https://github.com/informatievlaanderen/association-registry/commit/74d784f185ecf60bcb1a215e484f829236290b87))
* or-2259 add missing identity for removing locatie lookup projection ([80bb458](https://github.com/informatievlaanderen/association-registry/commit/80bb458fc2e0a90260e24d24e23a195d30ca2588))

# [8.108.0](https://github.com/informatievlaanderen/association-registry/compare/v8.107.3...v8.108.0) (2024-06-27)


### Bug Fixes

* or-2201 add low level output for flaky test on git ([36d94f0](https://github.com/informatievlaanderen/association-registry/commit/36d94f0bd624aefe6a3f5c2e4cc5e0b6e2d41635))
* or-2201 add otel-collector inside github workflows ([c910a70](https://github.com/informatievlaanderen/association-registry/commit/c910a70b34a06f5f6dd9595bfe48092e031ece16))
* or-2201 add otel-collector inside github workflows ([ecd2eab](https://github.com/informatievlaanderen/association-registry/commit/ecd2eab9ee1ba9f2c663c05b8e711e10f33c306e))
* or-2201 incorrect command argument for otel-collector ([407ede4](https://github.com/informatievlaanderen/association-registry/commit/407ede406f22f54606b32914b3491adef4f3803a))
* or-2201 location does not get removed while it should ([1f098df](https://github.com/informatievlaanderen/association-registry/commit/1f098df97d4177070047267168f2654dd2a0a80b))
* or-2201 location does not get removed while it should ([04a0f5d](https://github.com/informatievlaanderen/association-registry/commit/04a0f5db7473d0ae9cb2f52b69c109eaafa45daf))
* or-2201 skip faulty test for location duplicates ([80388f2](https://github.com/informatievlaanderen/association-registry/commit/80388f23daeb06163a28d957762ca0db9ec9cae6))
* or-2201 skip faulty test for location duplicates ([6ba7896](https://github.com/informatievlaanderen/association-registry/commit/6ba7896e4a5a9938074ab342ae0addd21a2329ce))
* or-2201 skip faulty test for location duplicates ([e0ac94c](https://github.com/informatievlaanderen/association-registry/commit/e0ac94cfa8d266d6f41e07b932c1274b62009a33))
* or-2201 update locatienaam in locatie duplicaat tests ([f5d6430](https://github.com/informatievlaanderen/association-registry/commit/f5d6430a2d7004f8a0f05343255ce65c2f47644a))
* or-2201 update otel-collector ([e6c5de2](https://github.com/informatievlaanderen/association-registry/commit/e6c5de25f6687f83111aa35de22f91958e233ac2))
* or-2201 workflow does not handle projections correctly ([1f141ac](https://github.com/informatievlaanderen/association-registry/commit/1f141ace7df2e6aeaf593a9a7ad6ff5674a06d4c))


### Features

* or-2201 locatie duplicates check for identical addresses after address match ([601ebd9](https://github.com/informatievlaanderen/association-registry/commit/601ebd9c46651e039c9e56723625326802b923cb))

## [8.107.3](https://github.com/informatievlaanderen/association-registry/compare/v8.107.2...v8.107.3) (2024-06-27)


### Bug Fixes

* or-2251 set max hoppersize on projections ([4fba6f7](https://github.com/informatievlaanderen/association-registry/commit/4fba6f763a601051b81765095533ab31be753148))

## [8.107.2](https://github.com/informatievlaanderen/association-registry/compare/v8.107.1...v8.107.2) (2024-06-25)


### Bug Fixes

* or-2251 don't skip certain errors while projecting ([959e652](https://github.com/informatievlaanderen/association-registry/commit/959e652bf800539fc4d5532b92e7674c9c1fed6c))

## [8.107.1](https://github.com/informatievlaanderen/association-registry/compare/v8.107.0...v8.107.1) (2024-06-24)


### Bug Fixes

* or-2235 public search determine all subscribers for wolverine handlers ([10c653e](https://github.com/informatievlaanderen/association-registry/commit/10c653e829074269150b8ecd53e24b04ae96346a))
* or-2235 use PubliekZoekProjectionHandler directly in MartenEventsConsumer ([889d8ed](https://github.com/informatievlaanderen/association-registry/commit/889d8ed896c776cdc6a4ad254f10a3fc22068536))

# [8.107.0](https://github.com/informatievlaanderen/association-registry/compare/v8.106.2...v8.107.0) (2024-06-24)


### Features

* or-2238 waitfor elastic on startup admin api ([1e675a8](https://github.com/informatievlaanderen/association-registry/commit/1e675a8c9c7f95d633d34afcd5f770abcff05e92))

## [8.106.2](https://github.com/informatievlaanderen/association-registry/compare/v8.106.1...v8.106.2) (2024-06-21)


### Bug Fixes

* only set type load mode, so missing storage is still built ([9fad9b7](https://github.com/informatievlaanderen/association-registry/commit/9fad9b7b53218fbae6472ea2b4d49e0104db25f1))

## [8.106.1](https://github.com/informatievlaanderen/association-registry/compare/v8.106.0...v8.106.1) (2024-06-20)


### Bug Fixes

* diagnose q=* exception ([72fa4ed](https://github.com/informatievlaanderen/association-registry/commit/72fa4ed8115225fe2f71cc7d40c1e06af5ff1ec3))

# [8.106.0](https://github.com/informatievlaanderen/association-registry/compare/v8.105.1...v8.106.0) (2024-06-20)


### Features

* or-1437 decorate adreswijziging met deelgemeente ([507843d](https://github.com/informatievlaanderen/association-registry/commit/507843d800a785c61bba48a7659d7bf22ebaa1c4))

## [8.105.1](https://github.com/informatievlaanderen/association-registry/compare/v8.105.0...v8.105.1) (2024-06-20)


### Bug Fixes

* or-1437 fix description adreswerdgewijzigd ([7ef3482](https://github.com/informatievlaanderen/association-registry/commit/7ef348235360d68a27ef326af3b108a89b6c2156))
* or-1437 handle unknown messages ([5a76aa8](https://github.com/informatievlaanderen/association-registry/commit/5a76aa8b71e2d020d743688d92a3602e6a5280ad))

# [8.105.0](https://github.com/informatievlaanderen/association-registry/compare/v8.104.0...v8.105.0) (2024-06-19)


### Bug Fixes

* or-1437 add default value for slackwebhookurl ([0372641](https://github.com/informatievlaanderen/association-registry/commit/03726413fdeb14ce63c3ac29b6bd539045ea65fc))
* or-1437 fix timestamp AdresWerdGewijzigdInAdressenregister and include in ConflictResolution ([2917a70](https://github.com/informatievlaanderen/association-registry/commit/2917a702c1ac0951ae00cbc352f6cae5432cd34b))


### Features

* or-1437 retry kafka consumer and add slack notification ([b95c090](https://github.com/informatievlaanderen/association-registry/commit/b95c090902ee5053a0571c875a8d6902cb629ffd))

# [8.104.0](https://github.com/informatievlaanderen/association-registry/compare/v8.103.1...v8.104.0) (2024-06-19)


### Features

* or-1437 implement idempotency for heradresseer ([ee6a0f0](https://github.com/informatievlaanderen/association-registry/commit/ee6a0f08d25ae98309b85e504acbb6de2000c392))

## [8.103.1](https://github.com/informatievlaanderen/association-registry/compare/v8.103.0...v8.103.1) (2024-06-17)


### Bug Fixes

* or-2203 use typed object io anonymous for historiek projection ([fdd06fd](https://github.com/informatievlaanderen/association-registry/commit/fdd06fdd9dcda16cf0ea94988f9615ad415a200c))

# [8.103.0](https://github.com/informatievlaanderen/association-registry/compare/v8.102.1...v8.103.0) (2024-06-17)


### Features

* or-1437 add AdresWerdGewijzigdInAdressenregister historiek projectie ([3d56d4e](https://github.com/informatievlaanderen/association-registry/commit/3d56d4eadcf142b7ed978cf15e3bc977c5265706))
* or-1437 add beheer zoek and dubbel detectie projections + fix flaky test ([2a48eb1](https://github.com/informatievlaanderen/association-registry/commit/2a48eb121586d039228fe2bbc1bd0c4e9f130170))
* or-1437 add publiek detail & zoek projections ([0245207](https://github.com/informatievlaanderen/association-registry/commit/0245207b98867ac5a31823098f4ba76ebee75a25))

## [8.102.1](https://github.com/informatievlaanderen/association-registry/compare/v8.102.0...v8.102.1) (2024-06-17)


### Bug Fixes

* or-1437 register settings because hostedservice gets picked up by wolverine prebuild ([0aad306](https://github.com/informatievlaanderen/association-registry/commit/0aad306cc7d8274aa24ab22f2a02bbdbb9ee59fb))

# [8.102.0](https://github.com/informatievlaanderen/association-registry/compare/v8.101.2...v8.102.0) (2024-06-14)


### Bug Fixes

* or-1437 correct appsettings syntax ([1c4bb8d](https://github.com/informatievlaanderen/association-registry/commit/1c4bb8d86a95802142a6ce73b536cf07d203c362))
* or-1437 move appsettings out of graroptions section ([aa56446](https://github.com/informatievlaanderen/association-registry/commit/aa56446258b4b18d71f08ca58a93c9a3bf2d45c5))


### Features

* or-1437 refactor grar options ([b973c36](https://github.com/informatievlaanderen/association-registry/commit/b973c360e1775045331b8dbba21d3d9002fc0de3))

## [8.101.2](https://github.com/informatievlaanderen/association-registry/compare/v8.101.1...v8.101.2) (2024-06-13)


### Bug Fixes

* or-1437 receive raw json because we're queueing via sqs wrapper ([015bb62](https://github.com/informatievlaanderen/association-registry/commit/015bb62f6c4318218dee8323e29af053fea1b80a))

## [8.101.1](https://github.com/informatievlaanderen/association-registry/compare/v8.101.0...v8.101.1) (2024-06-13)


### Bug Fixes

* or-1437 add validation checks for grarsync options section ([8f28d95](https://github.com/informatievlaanderen/association-registry/commit/8f28d95dd3c36863e1a89a5ee9c44ac1096e0c66))
* or-1437 add value for appsettings ([0f2d806](https://github.com/informatievlaanderen/association-registry/commit/0f2d806e0c9483a3f531a1d1d7428350f56d3f43))
* or-1437 add value for appsettings ([061a687](https://github.com/informatievlaanderen/association-registry/commit/061a687af088f13299ee6a4eb3aa9206e9c7a9e4))
* or-1437 faulty configuration for sqs client wrapper ([f0c899c](https://github.com/informatievlaanderen/association-registry/commit/f0c899c5dfa06eab5d2ef1d3051012c25ff3f4a8))

# [8.101.0](https://github.com/informatievlaanderen/association-registry/compare/v8.100.1...v8.101.0) (2024-06-13)


### Features

* or-1437 implement LocatieFinder ([9b0e5a7](https://github.com/informatievlaanderen/association-registry/commit/9b0e5a7d815c3fc5a6f2cd522122f0ca32c9da36))

## [8.100.1](https://github.com/informatievlaanderen/association-registry/compare/v8.100.0...v8.100.1) (2024-06-13)


### Bug Fixes

* or-1437 add logging for grar sync queue listener ([80350fc](https://github.com/informatievlaanderen/association-registry/commit/80350fc4ac4fdafb8e997ee76713621305361131))

# [8.100.0](https://github.com/informatievlaanderen/association-registry/compare/v8.99.1...v8.100.0) (2024-06-12)


### Bug Fixes

* or-1437 add default kafka setting ([96efca5](https://github.com/informatievlaanderen/association-registry/commit/96efca5e474954610f1f45155a89e2faac055399))
* or-1437 add kafka consumer ([d87e1bc](https://github.com/informatievlaanderen/association-registry/commit/d87e1bc76e3d31b163f52d2f1bf7ea7b4ef8a8f2))
* or-1437 add missing usings ([f168e0d](https://github.com/informatievlaanderen/association-registry/commit/f168e0d96442912cded7b2147135e471ee0975ab))
* or-1437 implement TeHeraddresserenLocatiesMapper ([d762653](https://github.com/informatievlaanderen/association-registry/commit/d762653f08ec04b011faad08949ae1455351dcc8))
* or-1437 kafka consumer mock for readdressing ([b06ba73](https://github.com/informatievlaanderen/association-registry/commit/b06ba73ba66a458fde80e85b7be536e8af4c9407))
* or-1437 update destructurama again ([500bb71](https://github.com/informatievlaanderen/association-registry/commit/500bb71ddf19430816d34ce9660bb06bc1da5aa3))
* or-1437 wishful implementation of HeradresseerLocatiesMessageHandler ([3080618](https://github.com/informatievlaanderen/association-registry/commit/30806183950f4a9baca9edcc7ff118ff1b1a6566))
* or-1437 wishful implementation of HeradresseerLocatiesMessageHandler ([787f6f6](https://github.com/informatievlaanderen/association-registry/commit/787f6f6f87aa7dd146383b8a03225bb3ae551e09))


### Features

* or-1437 add first tests and implementation TeHeradresserenLocatieMapper ([6e88a9e](https://github.com/informatievlaanderen/association-registry/commit/6e88a9e82cc6106e5f862283b33f018467741d50))
* or-1437 implement command side of grar sync ([4bf7ce1](https://github.com/informatievlaanderen/association-registry/commit/4bf7ce194ba18a4fb026cf44b4cbfbd07de82dbf))
* or-1437 implement HeradresseerLocatiesMessageHandler ([9836d42](https://github.com/informatievlaanderen/association-registry/commit/9836d42a04759d3e18a0e33f32fc9b9b9441d30c))

## [8.99.1](https://github.com/informatievlaanderen/association-registry/compare/v8.99.0...v8.99.1) (2024-06-06)


### Bug Fixes

* or-1566 remove unused enrichers ([e5bf09e](https://github.com/informatievlaanderen/association-registry/commit/e5bf09e9c06bd551a962f818c4c66c80af46cef3))
* or-1566 unify logging with serilog ([9a3ecce](https://github.com/informatievlaanderen/association-registry/commit/9a3ecce15065a600ff8558a50cc1545bd38b20ed))

# [8.99.0](https://github.com/informatievlaanderen/association-registry/compare/v8.98.26...v8.99.0) (2024-06-04)


### Features

* or-1566 remove redundant use of marten outbox ([12f9fc5](https://github.com/informatievlaanderen/association-registry/commit/12f9fc55ccde078570004873f32fd6465ecb0e8e))

## [8.98.26](https://github.com/informatievlaanderen/association-registry/compare/v8.98.25...v8.98.26) (2024-06-04)


### Bug Fixes

* or-1566 added missing reference to WolverineFx.Marten inside NuGet package ([cec0c4d](https://github.com/informatievlaanderen/association-registry/commit/cec0c4daa3c856e6ea941036a3751e38224b0b34))

## [8.98.25](https://github.com/informatievlaanderen/association-registry/compare/v8.98.24...v8.98.25) (2024-06-04)


### Bug Fixes

* or-1566 update versions workflows ([fe7d269](https://github.com/informatievlaanderen/association-registry/commit/fe7d269ccbbd8f6f1225fe91791ffee14590d237))

## [8.98.24](https://github.com/informatievlaanderen/association-registry/compare/v8.98.23...v8.98.24) (2024-06-03)


### Bug Fixes

* or-1566 log even more ([87ecfbe](https://github.com/informatievlaanderen/association-registry/commit/87ecfbe2374c8142068d7533cc2b0f7f373e32c9))

## [8.98.23](https://github.com/informatievlaanderen/association-registry/compare/v8.98.22...v8.98.23) (2024-06-03)


### Bug Fixes

* or-1566 add cert to trust store ([c8b7bd2](https://github.com/informatievlaanderen/association-registry/commit/c8b7bd22a4f983664649759c636ea9221b21b0cd))
* or-1566 cp cert to dist folder ([2fdc9c3](https://github.com/informatievlaanderen/association-registry/commit/2fdc9c39402fe4e3ff11da4da0a3ebda25888a86))
* or-1566 fix env var ([de5c229](https://github.com/informatievlaanderen/association-registry/commit/de5c229646bec9760200ea8927c9405c5621b763))
* or-1566 move cert action higher up ([bae483b](https://github.com/informatievlaanderen/association-registry/commit/bae483bf53febf67ac9edcff7dbfdcd423a3020b))
* or-1566 use secret directly ([ceed153](https://github.com/informatievlaanderen/association-registry/commit/ceed1536c7291347937e80630d1cf47ab89f1d4a))

## [8.98.22](https://github.com/informatievlaanderen/association-registry/compare/v8.98.21...v8.98.22) (2024-06-03)


### Bug Fixes

* or-1566 add more logging, and use non-func singleton for elastic client ([675d964](https://github.com/informatievlaanderen/association-registry/commit/675d964bd67ca131d05662651738338429090c7e))

## [8.98.21](https://github.com/informatievlaanderen/association-registry/compare/v8.98.20...v8.98.21) (2024-06-03)


### Bug Fixes

* or-1566 add more logging and fingerprint ([f994592](https://github.com/informatievlaanderen/association-registry/commit/f9945921c79b685e18a066fb1e9a7ac0788de74e))

## [8.98.20](https://github.com/informatievlaanderen/association-registry/compare/v8.98.19...v8.98.20) (2024-06-03)


### Bug Fixes

* or-1566 don't use swagger for projection host ([ab03eae](https://github.com/informatievlaanderen/association-registry/commit/ab03eae93b40fdd889b8f2441a30e74f4a93c5bb))


### Reverts

* Revert "fix: or-1566 decrease log levels for public api" ([bbc490f](https://github.com/informatievlaanderen/association-registry/commit/bbc490f50bafe6bc4458b9e1adfcb3f07ccb640c))

## [8.98.19](https://github.com/informatievlaanderen/association-registry/compare/v8.98.18...v8.98.19) (2024-06-03)


### Bug Fixes

* or-1566 add more logging ([6d7289f](https://github.com/informatievlaanderen/association-registry/commit/6d7289fb033e93cb36ab828bac8e2d83d4afc6aa))

## [8.98.18](https://github.com/informatievlaanderen/association-registry/compare/v8.98.17...v8.98.18) (2024-05-31)


### Bug Fixes

* or-1566 throw when search response is not valid ([e81900d](https://github.com/informatievlaanderen/association-registry/commit/e81900d2c94857f7d93a4a80f9e7b57eef07e819))
* or-1566 throw when search response is not valid ([e51a6fa](https://github.com/informatievlaanderen/association-registry/commit/e51a6fa750688b663e1159dd0eeae9365bac3e37))

## [8.98.17](https://github.com/informatievlaanderen/association-registry/compare/v8.98.16...v8.98.17) (2024-05-31)


### Bug Fixes

* or-1566 temp disable es cert validation ([d9f8344](https://github.com/informatievlaanderen/association-registry/commit/d9f8344c60d9c336602a2ee8156b815cab6ccb68))

## [8.98.16](https://github.com/informatievlaanderen/association-registry/compare/v8.98.15...v8.98.16) (2024-05-30)


### Bug Fixes

* or-1566 add logger and some checks to verenigingen response mapper ([63797ac](https://github.com/informatievlaanderen/association-registry/commit/63797aced6ed01007fcfab1e14db7cbc090fbe1d))

## [8.98.15](https://github.com/informatievlaanderen/association-registry/compare/v8.98.14...v8.98.15) (2024-05-30)


### Bug Fixes

* or-1566 use handler directly ([9ba30a2](https://github.com/informatievlaanderen/association-registry/commit/9ba30a29658c3f4b69bff50b1324b96b00b6fca0))


### Reverts

* Revert "fix: or-1566 use method injection" ([1240a57](https://github.com/informatievlaanderen/association-registry/commit/1240a57149bb097361ec676f3148fde02e708b3a))

## [8.98.14](https://github.com/informatievlaanderen/association-registry/compare/v8.98.13...v8.98.14) (2024-05-30)


### Bug Fixes

* or-1566 use method injection ([b6e9968](https://github.com/informatievlaanderen/association-registry/commit/b6e99681126ff988236738d9f4600dc0ef08d26a))

## [8.98.13](https://github.com/informatievlaanderen/association-registry/compare/v8.98.12...v8.98.13) (2024-05-30)


### Bug Fixes

* or-1566 register magda services and client as scoped ([e6ea834](https://github.com/informatievlaanderen/association-registry/commit/e6ea834aef303111cf83bb04b7d0b12b92e67151))

## [8.98.12](https://github.com/informatievlaanderen/association-registry/compare/v8.98.11...v8.98.12) (2024-05-30)


### Bug Fixes

* or-1566 add NPE checks ([1232f07](https://github.com/informatievlaanderen/association-registry/commit/1232f07c714f2cbacf4201e5a77d9da6faf611e0))

## [8.98.11](https://github.com/informatievlaanderen/association-registry/compare/v8.98.10...v8.98.11) (2024-05-30)


### Bug Fixes

* or-1566 add magda client as scoped ([0c5916c](https://github.com/informatievlaanderen/association-registry/commit/0c5916c64ddf22001009b87eafef37fe99d3afbe))

## [8.98.10](https://github.com/informatievlaanderen/association-registry/compare/v8.98.9...v8.98.10) (2024-05-29)


### Bug Fixes

* or-1566 add null argument checks ([9721a3d](https://github.com/informatievlaanderen/association-registry/commit/9721a3d66cb21f5bbc9559ec65c9ae9dfdcad984))

## [8.98.9](https://github.com/informatievlaanderen/association-registry/compare/v8.98.8...v8.98.9) (2024-05-29)


### Bug Fixes

* or-1566 use inputs ([56c6ace](https://github.com/informatievlaanderen/association-registry/commit/56c6acec4474e01beed0160ec6611d32880828bb))
* or-1566 use numeric revisions in both api and projection host ([16e641e](https://github.com/informatievlaanderen/association-registry/commit/16e641eba9cba117c37e48c0b13a5ec42d3c2600))


### Reverts

* Revert "fix: or-1566 split up responsibility for proj/event store ddl" ([4581132](https://github.com/informatievlaanderen/association-registry/commit/4581132e9f8229040793a16fcce59959fed0f481))
* Revert "fix: or-1566 add null argument checks" ([c2a6001](https://github.com/informatievlaanderen/association-registry/commit/c2a6001fa2d781dd7c9204622c96dc1e6f04c901))
* Revert "fix: or-1566 archive using inputs" ([50ebcb8](https://github.com/informatievlaanderen/association-registry/commit/50ebcb82e5be44a7fde8ab58934cf211b27cd503))
* Revert "fix: or-1566 register in both projection host and api" ([ff805ad](https://github.com/informatievlaanderen/association-registry/commit/ff805adce4336d8ca2b0a6728d85d0117166ff2e))
* Revert "fix: or-1566 use numeric revisions in both api and projection host" ([7d170cc](https://github.com/informatievlaanderen/association-registry/commit/7d170ccb24d91858504ad7c34ebc2ae131eb9738))
* Revert "fix: or-1566 apply changes on startup in projection host" ([36e690b](https://github.com/informatievlaanderen/association-registry/commit/36e690b72d273142b4d1c86b4a8efddfbadc8dc3))

## [8.98.8](https://github.com/informatievlaanderen/association-registry/compare/v8.98.7...v8.98.8) (2024-05-29)


### Bug Fixes

* or-1566 apply changes on startup in projection host ([7f9c52e](https://github.com/informatievlaanderen/association-registry/commit/7f9c52ec621d002a06cbe3189d848b38bce15625))

## [8.98.7](https://github.com/informatievlaanderen/association-registry/compare/v8.98.6...v8.98.7) (2024-05-29)


### Bug Fixes

* or-1566 use numeric revisions in both api and projection host ([47766e0](https://github.com/informatievlaanderen/association-registry/commit/47766e0e206408bf3f7e73bcd101486f64fc4ec4))

## [8.98.6](https://github.com/informatievlaanderen/association-registry/compare/v8.98.5...v8.98.6) (2024-05-29)


### Bug Fixes

* or-1566 add null argument checks ([bc72245](https://github.com/informatievlaanderen/association-registry/commit/bc72245adb6a10bc242e9156dee8a79c1e115b31))
* or-1566 archive using inputs ([56e626e](https://github.com/informatievlaanderen/association-registry/commit/56e626e9e0f3ab976aef849f916b6b5b3df587ad))
* or-1566 register in both projection host and api ([f2eb37b](https://github.com/informatievlaanderen/association-registry/commit/f2eb37b5fc3fe03902a6be358ff6583be9986391))
* or-1566 split up responsibility for proj/event store ddl ([e60ecd2](https://github.com/informatievlaanderen/association-registry/commit/e60ecd236acd0eaa39d129f2395d4e7b6e7af5d7))

## [8.98.5](https://github.com/informatievlaanderen/association-registry/compare/v8.98.4...v8.98.5) (2024-05-29)


### Bug Fixes

* or-1566 set up opentel for public api ([0b1b53a](https://github.com/informatievlaanderen/association-registry/commit/0b1b53a5efb92f614702e01f9268adb57ba08a37))

## [8.98.4](https://github.com/informatievlaanderen/association-registry/compare/v8.98.3...v8.98.4) (2024-05-29)


### Bug Fixes

* or-1566 decrease log levels for public api ([1cf7680](https://github.com/informatievlaanderen/association-registry/commit/1cf7680adfc82162e68e26b128c561116bab3967))

## [8.98.3](https://github.com/informatievlaanderen/association-registry/compare/v8.98.2...v8.98.3) (2024-05-27)


### Bug Fixes

* or-1566 don't persist ([d800a1b](https://github.com/informatievlaanderen/association-registry/commit/d800a1b29326a495b7192d97ba292d8565110bb3))
* or-1566 include sln info ([fd8c581](https://github.com/informatievlaanderen/association-registry/commit/fd8c5812c6e594d19d0a0157917ac46644e3d6dd))

## [8.98.2](https://github.com/informatievlaanderen/association-registry/compare/v8.98.1...v8.98.2) (2024-05-27)


### Bug Fixes

* or-1566 decrease log levels ([bf7fa8f](https://github.com/informatievlaanderen/association-registry/commit/bf7fa8fe1272e2caddf7ae2faead57915e954e09))

## [8.98.1](https://github.com/informatievlaanderen/association-registry/compare/v8.98.0...v8.98.1) (2024-05-27)


### Bug Fixes

* or-1566 re-include appsettings.json ([7b4b6a8](https://github.com/informatievlaanderen/association-registry/commit/7b4b6a8e860852030d9fb8506f6139ab92aabc0a))

# [8.98.0](https://github.com/informatievlaanderen/association-registry/compare/v8.97.1...v8.98.0) (2024-05-27)


### Bug Fixes

* or-1566 add using swagger redoc ([6d91dd1](https://github.com/informatievlaanderen/association-registry/commit/6d91dd120272fe4d7a937aeadb2f79793320942d))
* or-1566 build docker with script ([3a14e45](https://github.com/informatievlaanderen/association-registry/commit/3a14e45e2cfae49ae186f4a9b8bcc4261fa6213b))
* or-1566 integrate marten with wolverine ([975ccc1](https://github.com/informatievlaanderen/association-registry/commit/975ccc1c232dd5ba705732346f8334cd8d1a51d4))
* or-1566 publish from within src dir ([03629e2](https://github.com/informatievlaanderen/association-registry/commit/03629e205a9b6aa37d3cad9b41ec14b08f7675d6))
* or-1566 publish in release config ([6595a36](https://github.com/informatievlaanderen/association-registry/commit/6595a36075e1ac7757f8e4cfbe86c2b3a2b3b429))
* or-1566 readd opentelemetry ([d33a6db](https://github.com/informatievlaanderen/association-registry/commit/d33a6db70013bf2e2e1abd8153ce392f2f89760b))
* or-1566 remove duplicate initialize in tests ([161e9ae](https://github.com/informatievlaanderen/association-registry/commit/161e9ae9ab31953ccc7a6ae0920d0a2d0766713d))
* or-1566 update from main branch ([f8114f7](https://github.com/informatievlaanderen/association-registry/commit/f8114f7eec28f53192a9d2677f783c7631c3ce16))
* or-1566 update pre merge tests workflow ([7b1b6af](https://github.com/informatievlaanderen/association-registry/commit/7b1b6af2b8d2fce56dc4745e402725797e33b6f5))
* or-1566 upgrade to 8.0.5 ([317b73d](https://github.com/informatievlaanderen/association-registry/commit/317b73d29f982be7a0b44347ce6f6a66a4881910))
* or-1566 use collectorUrl io hard-coded string ([97e43df](https://github.com/informatievlaanderen/association-registry/commit/97e43df1ddd2293351ae8d86f62c7af2ae1bc449))
* or-1566 use configuration instead of http context to determine base uri ([a8f2f60](https://github.com/informatievlaanderen/association-registry/commit/a8f2f607792a805cde5cc00cd354f08447d3d800))
* or-1566 use correct condition for HasHeader ([aa669cb](https://github.com/informatievlaanderen/association-registry/commit/aa669cb5d08ea5ae372000ca29c27abd76cfec0e))
* or-1566 use csharp script for solution info ([822bc4d](https://github.com/informatievlaanderen/association-registry/commit/822bc4de3d187b5429d1789aa0c7803b6f11a4de))
* or-1566 use separate db ([bcfc4e7](https://github.com/informatievlaanderen/association-registry/commit/bcfc4e726780013a64fa85c3f3a6898440f7760d))
* or-1566 use vbr library to fix swagger docs ([16aed7d](https://github.com/informatievlaanderen/association-registry/commit/16aed7dbe53ba8a89a808de90666637a1d5d1343))


### Features

* or-1566 update to net8.0 for github workflows and docker files ([24c6eef](https://github.com/informatievlaanderen/association-registry/commit/24c6eefd7208c53ab4b31bf5d0bae48479d6fa56))
* update dotnet version with net8.0 ([ce42529](https://github.com/informatievlaanderen/association-registry/commit/ce425296a0dc0b9f1c74f82424c76f9c6e576b78))

## [8.97.1](https://github.com/informatievlaanderen/association-registry/compare/v8.97.0...v8.97.1) (2024-05-22)


### Bug Fixes

* or-1437 add adres puri to locatie lookup ([9c88651](https://github.com/informatievlaanderen/association-registry/commit/9c886511c06a04f325e3b16de61c84cbdf436d66))

# [8.97.0](https://github.com/informatievlaanderen/association-registry/compare/v8.96.4...v8.97.0) (2024-05-22)


### Bug Fixes

* paket downgrade marten to 6.0 ([91d9c02](https://github.com/informatievlaanderen/association-registry/commit/91d9c027caa6b5d1058c9ddb5434a2fda3139a19))


### Features

* or-1437 refactor locatie lookup projections ([29963ad](https://github.com/informatievlaanderen/association-registry/commit/29963ad12d3a7cf01d330879e0c87dbd5ec59454))

## [8.96.4](https://github.com/informatievlaanderen/association-registry/compare/v8.96.3...v8.96.4) (2024-05-16)


### Bug Fixes

* or-1437 register missing document types ([ee14d47](https://github.com/informatievlaanderen/association-registry/commit/ee14d47df8da51707556c4d38fcb822a6426cede))

## [8.96.3](https://github.com/informatievlaanderen/association-registry/compare/v8.96.2...v8.96.3) (2024-05-16)


### Bug Fixes

* or-1437 upsert and delete locatie lookup projections ([5649813](https://github.com/informatievlaanderen/association-registry/commit/5649813f789e2d19a652a289da4dd2b3720bbb84))

## [8.96.2](https://github.com/informatievlaanderen/association-registry/compare/v8.96.1...v8.96.2) (2024-05-15)


### Bug Fixes

* or-1437 incorrect delete statement inside location lookup ([9bb339f](https://github.com/informatievlaanderen/association-registry/commit/9bb339f8d52344c57dc557278cf313edd1837825))
* or-1437 incorrect delete statement inside location lookup ([c05a823](https://github.com/informatievlaanderen/association-registry/commit/c05a8232f32a9b257e54d3aa95cc8242f76f6832))

## [8.96.1](https://github.com/informatievlaanderen/association-registry/compare/v8.96.0...v8.96.1) (2024-05-15)


### Bug Fixes

* or-1437 incorrect delete statement inside location lookup ([3d4419c](https://github.com/informatievlaanderen/association-registry/commit/3d4419c4eb8e6d0bf86192c8ae2bcacd624fb236))

# [8.96.0](https://github.com/informatievlaanderen/association-registry/compare/v8.95.0...v8.96.0) (2024-05-15)


### Features

* or-1437 add event handlers for location lookup projection ([8adc314](https://github.com/informatievlaanderen/association-registry/commit/8adc3145760a64e8554709ea87481e3e7ccf4410))

# [8.95.0](https://github.com/informatievlaanderen/association-registry/compare/v8.94.1...v8.95.0) (2024-05-15)


### Features

* or-1437 add locatie lookup projection endpoins ([3afb815](https://github.com/informatievlaanderen/association-registry/commit/3afb81586d1d7b549b788e7da0ce96da0ff5c48e))

## [8.94.1](https://github.com/informatievlaanderen/association-registry/compare/v8.94.0...v8.94.1) (2024-05-15)


### Bug Fixes

* or-2184 remove native wolverine dlq ([2e55801](https://github.com/informatievlaanderen/association-registry/commit/2e558010b0eb719ed1bc4ec3864efbdd0cff2941))

# [8.94.0](https://github.com/informatievlaanderen/association-registry/compare/v8.93.0...v8.94.0) (2024-05-14)


### Features

* or-2195 resolve pre-conflicts ([1f3415f](https://github.com/informatievlaanderen/association-registry/commit/1f3415feae1fc55d069ac210141dccebd123f7d8))

# [8.93.0](https://github.com/informatievlaanderen/association-registry/compare/v8.92.2...v8.93.0) (2024-05-13)


### Features

* or-2195 add event conflict resolution ([c726e7e](https://github.com/informatievlaanderen/association-registry/commit/c726e7e9fefd2ea213f2de892b265315ed2dc622))

## [8.92.2](https://github.com/informatievlaanderen/association-registry/compare/v8.92.1...v8.92.2) (2024-05-13)


### Bug Fixes

* update faulty nightly build workflow ([c2189a9](https://github.com/informatievlaanderen/association-registry/commit/c2189a9ae13ee77f8d8afa16df6955ea01b80dd7))

## [8.92.1](https://github.com/informatievlaanderen/association-registry/compare/v8.92.0...v8.92.1) (2024-05-03)


### Bug Fixes

* or-2187 update metadata when syncing with kbo and grar ([b17b0d6](https://github.com/informatievlaanderen/association-registry/commit/b17b0d67952e43a5e68d1f05ccf3ca39ac5b5ace))

# [8.92.0](https://github.com/informatievlaanderen/association-registry/compare/v8.91.7...v8.92.0) (2024-05-03)


### Features

* hotfix workflow manually triggered ([499fcbb](https://github.com/informatievlaanderen/association-registry/commit/499fcbb7390765b2050b303c7445d2384fd5a65f))

## [8.91.7](https://github.com/informatievlaanderen/association-registry/compare/v8.91.6...v8.91.7) (2024-04-30)


### Bug Fixes

* skip address match on maatschappelijke zetel werd overgenomen ([44f9aa2](https://github.com/informatievlaanderen/association-registry/commit/44f9aa2325c8c85b41f36716e1e978136657ecdb))

## [8.91.6](https://github.com/informatievlaanderen/association-registry/compare/v8.91.5...v8.91.6) (2024-04-29)


### Bug Fixes

* or-2183 port admin projectionhost ([bdbf63e](https://github.com/informatievlaanderen/association-registry/commit/bdbf63e7f451a9a2739af43662aba1d8967e8c37))

## [8.91.5](https://github.com/informatievlaanderen/association-registry/compare/v8.91.4...v8.91.5) (2024-04-29)


### Bug Fixes

* or-2183 don't use distributed locks since marten already handles this ([3e2ed2e](https://github.com/informatievlaanderen/association-registry/commit/3e2ed2e041d93b7eaaf6d4808884cd0dd6b08792))

## [8.91.4](https://github.com/informatievlaanderen/association-registry/compare/v8.91.3...v8.91.4) (2024-04-25)


### Bug Fixes

* or-2134 allow matching address on kbo verenigingen ([64a512a](https://github.com/informatievlaanderen/association-registry/commit/64a512aa08d1aa9129b9b42196e8fb572ce953cc))

## [8.91.3](https://github.com/informatievlaanderen/association-registry/compare/v8.91.2...v8.91.3) (2024-04-25)


### Bug Fixes

* or-1821 fix identificator nullref on get address adresmatch ([ead2f25](https://github.com/informatievlaanderen/association-registry/commit/ead2f25965fe7976e532de965015eb073cb6ed15))

## [8.91.2](https://github.com/informatievlaanderen/association-registry/compare/v8.91.1...v8.91.2) (2024-04-25)


### Bug Fixes

* or-1821 fix take over original municipality name adresmatch ([21658a6](https://github.com/informatievlaanderen/association-registry/commit/21658a6f1417fb3cf7767036046da0e75600fecd))
* or-2147 remove startdatum format and pattern from patch vereniging ([5c98ebe](https://github.com/informatievlaanderen/association-registry/commit/5c98ebeba3a72f5c032bbac22fe9ee4d2cd9305a))

## [8.91.1](https://github.com/informatievlaanderen/association-registry/compare/v8.91.0...v8.91.1) (2024-04-24)


### Bug Fixes

* or-1821 don't handle unused events ([b6c1ff1](https://github.com/informatievlaanderen/association-registry/commit/b6c1ff1c9dcc5ac71d4092f5f10493f28c1c9f07))

# [8.91.0](https://github.com/informatievlaanderen/association-registry/compare/v8.90.1...v8.91.0) (2024-04-23)


### Bug Fixes

* or-1821 conditionally send adres match message if location name changed ([aa4d8f8](https://github.com/informatievlaanderen/association-registry/commit/aa4d8f8fac7132d2473f96b7e886b4bd7f3e726c))
* or-1821 duplicate detection evenst consumer did not listen to address match events ([9c8ecc2](https://github.com/informatievlaanderen/association-registry/commit/9c8ecc27831c1e139a5b0c9f9c45f86c22d5b103))
* or-1821 fix grarhttpclient registration ([ce95afe](https://github.com/informatievlaanderen/association-registry/commit/ce95afe97dbca3b32e4a8ba9825d094ebe8244bc))
* OR-1821 Fix remove/sync concurrency bug ([17bf827](https://github.com/informatievlaanderen/association-registry/commit/17bf827e1150f3b444c23b3e40b4c87aa4f45d5c))
* OR-1821 fixed concurrency issue by decreasing parallellism ([5d09fc6](https://github.com/informatievlaanderen/association-registry/commit/5d09fc6b6903d4b4e38359df32bd0ef09f18975b))
* or-1821 isPrimair reset on elastic projections, add bad request handling for grar client ([7587dba](https://github.com/informatievlaanderen/association-registry/commit/7587dbae2e0fa82da952059c0dfce7b829aed019))
* or-1821 perform address match for KBO registration and sync updates ([2d9a556](https://github.com/informatievlaanderen/association-registry/commit/2d9a55622620fd8d64053df878bc69f86a232a85))


### Features

* or-1821 remove addres id on addressmatch events in state ([049452b](https://github.com/informatievlaanderen/association-registry/commit/049452b27532b2bee8ff3d057a9450b7e9ab16db))
* or-1821 remove address id in projections when address not found ([acbf093](https://github.com/informatievlaanderen/association-registry/commit/acbf09320655100aff36c190434b5e937f69c625))

## [8.90.1](https://github.com/informatievlaanderen/association-registry/compare/v8.90.0...v8.90.1) (2024-04-16)


### Bug Fixes

* or-1821 wolverine transport configuration ([f226101](https://github.com/informatievlaanderen/association-registry/commit/f22610120d3744bd4d3d3346dc2f13ab93cab047))

# [8.90.0](https://github.com/informatievlaanderen/association-registry/compare/v8.89.0...v8.90.0) (2024-04-15)


### Features

* or-2134 registreer inschrijving when syncing with kbo ([0b012b7](https://github.com/informatievlaanderen/association-registry/commit/0b012b7f77c0918aba848de1c2e7d0a3538bfa4d))

# [8.89.0](https://github.com/informatievlaanderen/association-registry/compare/v8.88.0...v8.89.0) (2024-04-15)


### Features

* or-2134 add sub-packages ([31b2708](https://github.com/informatievlaanderen/association-registry/commit/31b270859b8da74b5a14dec693a7e4356415d160))

# [8.88.0](https://github.com/informatievlaanderen/association-registry/compare/v8.87.6...v8.88.0) (2024-04-15)


### Features

* or-2134 registreer inschrijving when syncing from kbo ([a32180d](https://github.com/informatievlaanderen/association-registry/commit/a32180d912a2e40ce1a9fdcf94cb01a405c14a81))

## [8.87.6](https://github.com/informatievlaanderen/association-registry/compare/v8.87.5...v8.87.6) (2024-04-11)


### Bug Fixes

* or-1821 deelgemeente in postal information decorator ([a1f8487](https://github.com/informatievlaanderen/association-registry/commit/a1f84874a7c1dcf80ae27e89e6f4a6e4d94a0aa5))
* or-1821 ovo code for address match initiator ([4c6120a](https://github.com/informatievlaanderen/association-registry/commit/4c6120a487cda201753e5a33ee062a8ef50a143e))

## [8.87.5](https://github.com/informatievlaanderen/association-registry/compare/v8.87.4...v8.87.5) (2024-04-11)


### Bug Fixes

* or-1821 fix configuration options for tests admin api ([ad42712](https://github.com/informatievlaanderen/association-registry/commit/ad4271270dea3fae0b23bb876979edf7857aa610))
* or-1821 wolverine transport configuration ([8a89fb0](https://github.com/informatievlaanderen/association-registry/commit/8a89fb0e94effebb45a595c9aabb71236cef878f))

## [8.87.4](https://github.com/informatievlaanderen/association-registry/compare/v8.87.3...v8.87.4) (2024-04-11)


### Bug Fixes

* or-1821 remove wolverine artifact workflow optimization ([8a5e5fc](https://github.com/informatievlaanderen/association-registry/commit/8a5e5fc745942deac5c757cc10d930c5b73ac461))

## [8.87.3](https://github.com/informatievlaanderen/association-registry/compare/v8.87.2...v8.87.3) (2024-04-11)


### Bug Fixes

* or-1821 autoprovision sqs queue ([c2f3ee5](https://github.com/informatievlaanderen/association-registry/commit/c2f3ee51d525be2b566493ecba06724a0b788b9c))

## [8.87.2](https://github.com/informatievlaanderen/association-registry/compare/v8.87.1...v8.87.2) (2024-04-11)


### Bug Fixes

* or-1821 fix sqs transport service url ([38e6ae0](https://github.com/informatievlaanderen/association-registry/commit/38e6ae003aab6d62409ed0956f87356fad660ba1))

## [8.87.1](https://github.com/informatievlaanderen/association-registry/compare/v8.87.0...v8.87.1) (2024-04-11)


### Bug Fixes

* or-1821 sqs transport should have correct region endpoint ([1e30317](https://github.com/informatievlaanderen/association-registry/commit/1e303170fd6d5503ba11f4e58763a96a53c509b1))

# [8.87.0](https://github.com/informatievlaanderen/association-registry/compare/v8.86.0...v8.87.0) (2024-04-11)


### Features

* or-1821 fix data and text from beheer historiek ([423b055](https://github.com/informatievlaanderen/association-registry/commit/423b055bd2261eadac11e156c0114a40168c9dea))

# [8.86.0](https://github.com/informatievlaanderen/association-registry/compare/v8.85.10...v8.86.0) (2024-04-11)


### Bug Fixes

* or-1821 add log output from localstack container ([68693ed](https://github.com/informatievlaanderen/association-registry/commit/68693edb644857aab7c6abd27b6677735e9b7c05))
* or-1821 localstack eu-west-1 region and work without autoprovision ([e558ed5](https://github.com/informatievlaanderen/association-registry/commit/e558ed5a5c5b9e813b9da6040c874aca03df212a))
* or-1821 projection update for adres match events ([488f1ba](https://github.com/informatievlaanderen/association-registry/commit/488f1ba19fa3254c538002664d05078d540e73c5))
* or-1821 tests grar integration ([00f3981](https://github.com/informatievlaanderen/association-registry/commit/00f3981b959003c7c1ade51b53bd60abefa42e78))
* or-1832 address match for location added and location changed ([ff4865a](https://github.com/informatievlaanderen/association-registry/commit/ff4865ac088fdbb5a6e08a32300bf1403b3af7ed))
* use polly retry on wolverine message handling ([d7bf023](https://github.com/informatievlaanderen/association-registry/commit/d7bf023bcd75ed4b1a99e51faa77714bd2441017))


### Features

* address match implementation ([e4f3e89](https://github.com/informatievlaanderen/association-registry/commit/e4f3e89294a175925ec47bae8044d483ddda2ac2))
* or-1821 add addressmatch projection handling ([7326d6f](https://github.com/informatievlaanderen/association-registry/commit/7326d6fabaae44a048d3c71c5d3219195f194288))
* or-1821 add localstack in premerge tests and main workflow ([ec6c302](https://github.com/informatievlaanderen/association-registry/commit/ec6c302cd668cb7fa12f8205b99d1173de178375))
* or-1821 address match ([9858cff](https://github.com/informatievlaanderen/association-registry/commit/9858cffa501aa04663ee42305d524b459e1919b2))
* or-1821 adres match testing cases for RegistreerFeitelijkeVereniging, LocatieWerdGewijzigd, LocatieWerdToegevoegd ([a6d48dd](https://github.com/informatievlaanderen/association-registry/commit/a6d48ddcf5d97baf16c37a0af8bb576261e4ba3c))
* or-1821 implementation and tests for postal information ([99af06c](https://github.com/informatievlaanderen/association-registry/commit/99af06c27d29f2838b8c15163a6e2a78f39444de))
* or-1821 wolverine startup ([2223743](https://github.com/informatievlaanderen/association-registry/commit/22237434245bf0e66e3fe7cc49632b8df811d19c))

## [8.85.10](https://github.com/informatievlaanderen/association-registry/compare/v8.85.9...v8.85.10) (2024-04-10)


### Bug Fixes

* add logging for magda call references ([8ebfb8a](https://github.com/informatievlaanderen/association-registry/commit/8ebfb8a2677432afa81357e7cc39c9246eb891fa))
* production magda call references ([2df5946](https://github.com/informatievlaanderen/association-registry/commit/2df59468bc5d566dbfbb87a215addff501f2d1a4))

## [8.85.9](https://github.com/informatievlaanderen/association-registry/compare/v8.85.8...v8.85.9) (2024-04-10)


### Bug Fixes

* production logging for magda call reference ([a040b08](https://github.com/informatievlaanderen/association-registry/commit/a040b08c34144f1ed1d05f088049b398af3165b6))

## [8.85.8](https://github.com/informatievlaanderen/association-registry/compare/v8.85.7...v8.85.8) (2024-04-02)


### Bug Fixes

* add security policy name and application settings ([a6358cf](https://github.com/informatievlaanderen/association-registry/commit/a6358cf7ff211b70e5e6bc8328ef0c0f8274edb1))

## [8.85.7](https://github.com/informatievlaanderen/association-registry/compare/v8.85.6...v8.85.7) (2024-03-26)


### Bug Fixes

* or-2130 add authorization and api explorer settings ([23f93c1](https://github.com/informatievlaanderen/association-registry/commit/23f93c1e459655280acd8eb5753a062cb045a5b4))

## [8.85.6](https://github.com/informatievlaanderen/association-registry/compare/v8.85.5...v8.85.6) (2024-03-25)


### Bug Fixes

* or-2056 correct startdatum ([0bf910c](https://github.com/informatievlaanderen/association-registry/commit/0bf910cd04d0648dbe0b868edac24fc39e010e47))

## [8.85.5](https://github.com/informatievlaanderen/association-registry/compare/v8.85.4...v8.85.5) (2024-03-25)


### Bug Fixes

* or-2151 Names should not return null ([f8cd6ec](https://github.com/informatievlaanderen/association-registry/commit/f8cd6ec8147cefe31e78437d6466c199f0d528e9))

## [8.85.4](https://github.com/informatievlaanderen/association-registry/compare/v8.85.3...v8.85.4) (2024-03-19)


### Bug Fixes

* or-2056 add default rebuild configuration values ([a1f8869](https://github.com/informatievlaanderen/association-registry/commit/a1f8869303c5500728ac5564b3f57483690c5b63))
* or-2056 add entry in VerenigingZoekDocumentMapping to include startdatum and einddatum ([c50ca8b](https://github.com/informatievlaanderen/association-registry/commit/c50ca8b4898a7f0d275f62cc0d8aba30ad77522b))
* or-2056 add rebuild capability for acm projection ([174022f](https://github.com/informatievlaanderen/association-registry/commit/174022f0a663f8678664e9c370aad61f1594c295))
* or-2056 add startdatum and einddatum in beheer zoek ([4dfb701](https://github.com/informatievlaanderen/association-registry/commit/4dfb701a1b4a745af681595f6f8a27cb9c993171))

## [8.85.3](https://github.com/informatievlaanderen/association-registry/compare/v8.85.2...v8.85.3) (2024-03-18)

## [8.85.2](https://github.com/informatievlaanderen/association-registry/compare/v8.85.1...v8.85.2) (2024-03-14)


### Bug Fixes

* try fix nuget package artifacts for magda ([7f61d9c](https://github.com/informatievlaanderen/association-registry/commit/7f61d9cb4046b152bcddfaba29e15704480859ae))

## [8.85.1](https://github.com/informatievlaanderen/association-registry/compare/v8.85.0...v8.85.1) (2024-03-14)


### Bug Fixes

* try fix nuget package artifacts ([0c06f74](https://github.com/informatievlaanderen/association-registry/commit/0c06f7497d340ba0c2ef2b2e50774a3b89186e24))

# [8.85.0](https://github.com/informatievlaanderen/association-registry/compare/v8.84.0...v8.85.0) (2024-03-14)


### Bug Fixes

* or-2107 don't duplicate path in nuget artifact download ([9555235](https://github.com/informatievlaanderen/association-registry/commit/9555235f2d48b8fb946fa1aa7ca0e032ec9a4301))


### Features

* or-2032 show synced verenigingen in kbo sync historiek ([f8efcd6](https://github.com/informatievlaanderen/association-registry/commit/f8efcd606c2f0f15709f0b4afca0c69eb8a0270f))

# [8.84.0](https://github.com/informatievlaanderen/association-registry/compare/v8.83.2...v8.84.0) (2024-03-14)


### Features

* or-2103 add sync endpoint ([a0cf11b](https://github.com/informatievlaanderen/association-registry/commit/a0cf11b3e2b4adcc3340dcbb22e36c61736bb84e))
* or-2103 allow sync of individual vereniging ([a27af1a](https://github.com/informatievlaanderen/association-registry/commit/a27af1aadfb170e8e3aed426a25a932dbcd8e8ff))
* or-2103 update swagger docs ([5b1efdd](https://github.com/informatievlaanderen/association-registry/commit/5b1efddd97ad59feb332ac2e7a4529db5c22e6be))

## [8.83.2](https://github.com/informatievlaanderen/association-registry/compare/v8.83.1...v8.83.2) (2024-03-13)


### Bug Fixes

* add notifier registration ([df63f3f](https://github.com/informatievlaanderen/association-registry/commit/df63f3fad9b02d4f7af3670c1bf5c66246cbe365))

## [8.83.1](https://github.com/informatievlaanderen/association-registry/compare/v8.83.0...v8.83.1) (2024-03-12)


### Bug Fixes

* prevent double name in path ([eb16f80](https://github.com/informatievlaanderen/association-registry/commit/eb16f805e72c6f991231dd556010f3fa9c29a321))

# [8.83.0](https://github.com/informatievlaanderen/association-registry/compare/v8.82.1...v8.83.0) (2024-03-12)


### Bug Fixes

* minor change on workflow file ([7f504c6](https://github.com/informatievlaanderen/association-registry/commit/7f504c64e01dc9592d9e1df4ec79d83ef0a11162))
* or-1282 disable code coverage results in pipeline ([d287b5f](https://github.com/informatievlaanderen/association-registry/commit/d287b5fa5141e5d439f5e2b1bbfaa8db44e4a1fc))
* or-2107 attempt nuget pipeline ([28e37d1](https://github.com/informatievlaanderen/association-registry/commit/28e37d1119ad28ce34533a69239e11be61441fc4))


### Features

* or-1282 small final changes ([b624cff](https://github.com/informatievlaanderen/association-registry/commit/b624cffd0bd98ea4e9bee5bff853667f8d5d99bc))
* or-1818 add missing projections ([c08a965](https://github.com/informatievlaanderen/association-registry/commit/c08a9656affdefb99c411059fec21581bfd3db3a))
* or-2127 add isHoofdvertegenwoordigerVan ([6df4052](https://github.com/informatievlaanderen/association-registry/commit/6df40528288b9ff0f16b4ee214390caecb858f79))

## [8.82.1](https://github.com/informatievlaanderen/association-registry/compare/v8.82.0...v8.82.1) (2024-03-11)


### Bug Fixes

* update visibility markers for the MagdaGeefVerenigingService to allow override ([c7ccc99](https://github.com/informatievlaanderen/association-registry/commit/c7ccc99dd5451a9ba61295ff8baa4e9303037cff))

# [8.82.0](https://github.com/informatievlaanderen/association-registry/compare/v8.81.1...v8.82.0) (2024-03-11)


### Features

* enable renovate ([9c155c9](https://github.com/informatievlaanderen/association-registry/commit/9c155c9e9e5faccc8fbb10e3fe1fe42532e50bd8))
* or-1818 notify when KboSync fails ([5db46b7](https://github.com/informatievlaanderen/association-registry/commit/5db46b78d579f113d6e4ef44c4b4b3a02a52243d))

## [8.81.1](https://github.com/informatievlaanderen/association-registry/compare/v8.81.0...v8.81.1) (2024-03-08)


### Bug Fixes

* update download artifact ([cb4c33b](https://github.com/informatievlaanderen/association-registry/commit/cb4c33b1bb70fb3282ee4fcc57142b9f050d8da4))

# [8.81.0](https://github.com/informatievlaanderen/association-registry/compare/v8.80.0...v8.81.0) (2024-03-08)


### Bug Fixes

* add region endpoint for amazon sqs client ([35ddc31](https://github.com/informatievlaanderen/association-registry/commit/35ddc31c25c696d36417b65e1c856a226c0f7005))
* or-2107 perform catchup on RegistreerInschrijving ([b5e8c54](https://github.com/informatievlaanderen/association-registry/commit/b5e8c54ff10f98a4f644bd9b75d73fce03025c0e))


### Features

* or-2107 catchup RegistreerInschrijving ([a3ad177](https://github.com/informatievlaanderen/association-registry/commit/a3ad177bf4493998eedd600b1b804ff66c632d12))

# [8.80.0](https://github.com/informatievlaanderen/association-registry/compare/v8.79.0...v8.80.0) (2024-03-07)


### Bug Fixes

* or-2097 add or update maatschappelijke zetel from kbo ([fee5fd5](https://github.com/informatievlaanderen/association-registry/commit/fee5fd5a88299d8f80039e9e81af83276f956c93))
* or-2102 check if verenigingVolgensMagda was succes ([4916122](https://github.com/informatievlaanderen/association-registry/commit/49161223e2f54182347263e0c0f6cb6b80730aee))


### Features

* or-1818 stop vereniging on sync ([5e7c0aa](https://github.com/informatievlaanderen/association-registry/commit/5e7c0aa789fce10219fc1c1659c9ee16c2f4320a))
* or-2097 sync maatschappelijke zetel ([5fce42e](https://github.com/informatievlaanderen/association-registry/commit/5fce42e79a9b94416fc424fbea45cf2f3fb3278b))
* or-2102 change rechtsvorm on sync with KBO ([35f13f8](https://github.com/informatievlaanderen/association-registry/commit/35f13f8099cfffd22f476ac6eb8367ab9d11b14c))
* or-2102 defend agains null from magda ([b3acc33](https://github.com/informatievlaanderen/association-registry/commit/b3acc33aff1c91dc226b4f5afc042f02af7cf7e0))
* or-2102 defend against sync with unknown KboNummer ([c8008bd](https://github.com/informatievlaanderen/association-registry/commit/c8008bdcd799a611f1eb91a646feff945bb7136c))

# [8.79.0](https://github.com/informatievlaanderen/association-registry/compare/v8.78.0...v8.79.0) (2024-03-05)


### Features

* or-2031 registreer inschrijving when adding kbo verenigingen ([8dce845](https://github.com/informatievlaanderen/association-registry/commit/8dce8450d9af41f29b1a45ac10fb2625569c4da6))

# [8.78.0](https://github.com/informatievlaanderen/association-registry/compare/v8.77.0...v8.78.0) (2024-03-01)


### Features

* or-2101 sync Startdatum ([9533b48](https://github.com/informatievlaanderen/association-registry/commit/9533b4888c58285d15fdda5dd3fe83e4d43935bb))

# [8.77.0](https://github.com/informatievlaanderen/association-registry/compare/v8.76.0...v8.77.0) (2024-02-29)


### Features

* or-2110 add invalid contactgeven on sync ([8ad008c](https://github.com/informatievlaanderen/association-registry/commit/8ad008c4257f7bd5a6a8624ad81c69e4611293fc))
* or-2111 dont overrule contactgegeven when it has a beschrijving ([5b65e15](https://github.com/informatievlaanderen/association-registry/commit/5b65e15ab0443d30f6cf936d02a88201b8ae50fd))

# [8.76.0](https://github.com/informatievlaanderen/association-registry/compare/v8.75.0...v8.76.0) (2024-02-29)


### Features

* or-1282 add type for geregistreerde organisatie ([0f832fa](https://github.com/informatievlaanderen/association-registry/commit/0f832fa0526449a41f369b6f0226670ef301e4d7))
* or-2106 sync kbo can take over existing contactgegevens ([a1e9c0c](https://github.com/informatievlaanderen/association-registry/commit/a1e9c0cbfe26f1a24caefdbd3a9ce7fb45e229c5))

# [8.75.0](https://github.com/informatievlaanderen/association-registry/compare/v8.74.0...v8.75.0) (2024-02-28)


### Features

* or-2032 add dependencies to magda package ([9e81df1](https://github.com/informatievlaanderen/association-registry/commit/9e81df19eb0477542a59fc677b483d64efec4f91))

# [8.74.0](https://github.com/informatievlaanderen/association-registry/compare/v8.73.0...v8.74.0) (2024-02-28)


### Features

* or-2098 add new contactgegeven on sync ([a37fee1](https://github.com/informatievlaanderen/association-registry/commit/a37fee15bb1e3041fd91fe1133fc23c820a0bb4e))

# [8.73.0](https://github.com/informatievlaanderen/association-registry/compare/v8.72.0...v8.73.0) (2024-02-27)


### Features

* or-2099 remove contactgegeven on sync ([09affd1](https://github.com/informatievlaanderen/association-registry/commit/09affd170a0e3d15ee6c95b2e0c62ec121a3c915))

# [8.72.0](https://github.com/informatievlaanderen/association-registry/compare/v8.71.0...v8.72.0) (2024-02-27)


### Bug Fixes

* failing test ([d196ad9](https://github.com/informatievlaanderen/association-registry/commit/d196ad9a249b656a0fb3648900bfc73288d9eae5))


### Features

* call magda on sync with Kbo and refactor ([20bea02](https://github.com/informatievlaanderen/association-registry/commit/20bea02380c189692ecceb6bfa85d8172b91b202))

# [8.71.0](https://github.com/informatievlaanderen/association-registry/compare/v8.70.1...v8.71.0) (2024-02-27)


### Bug Fixes

* or-2100 fix test ([3d4d4dc](https://github.com/informatievlaanderen/association-registry/commit/3d4d4dc954e699b76ca9255af6a8e75588e7e24a))
* or-2105 fix contacttype issue with KBO ([883cff6](https://github.com/informatievlaanderen/association-registry/commit/883cff6c44329b06b88f6b1f36e43e0338ec520c))


### Features

* or-2100 update contactgegeven from KBO ([c73919d](https://github.com/informatievlaanderen/association-registry/commit/c73919d53a78b65422a301292aeb727a6ff7ad4e))
* or-2105 remove contactgegevens if invalid ([39b8c3f](https://github.com/informatievlaanderen/association-registry/commit/39b8c3f37c69325c6f107f549d26a13b6579c30f))
* or-2105 remove socialMedia from Kbo types ([9771439](https://github.com/informatievlaanderen/association-registry/commit/97714397335739f383969e056feca0d4c76e47b3))

## [8.70.1](https://github.com/informatievlaanderen/association-registry/compare/v8.70.0...v8.70.1) (2024-02-24)


### Bug Fixes

* update visibility markers on MagdaGeefVerenigingService ([2acc1bf](https://github.com/informatievlaanderen/association-registry/commit/2acc1bfd53c78d7273486107a2fb7ff7bcd77d3b))

# [8.70.0](https://github.com/informatievlaanderen/association-registry/compare/v8.69.1...v8.70.0) (2024-02-24)


### Bug Fixes

* add build.fsx line again ([109f893](https://github.com/informatievlaanderen/association-registry/commit/109f893201aa1ec00e88c98dbebabe93e96c74db))
* correct dotnet version for service references ([5b8e368](https://github.com/informatievlaanderen/association-registry/commit/5b8e3681ff092465615a2c12a63fd557fd2e95ee))


### Features

* add package support for MAGDA ([e2efff9](https://github.com/informatievlaanderen/association-registry/commit/e2efff969ccc458335402b72f5e668dd82e4873b))
* refactor all MAGDA stuff into single project for NuGet package ([43e03bf](https://github.com/informatievlaanderen/association-registry/commit/43e03bf837757c732d28895096e40f490fbf50e6))

## [8.69.1](https://github.com/informatievlaanderen/association-registry/compare/v8.69.0...v8.69.1) (2024-02-23)


### Bug Fixes

* type inside workflow file ([194a4b9](https://github.com/informatievlaanderen/association-registry/commit/194a4b9363063745dc7f2658a9cb7d5a47a7d601))

# [8.69.0](https://github.com/informatievlaanderen/association-registry/compare/v8.68.0...v8.69.0) (2024-02-23)


### Bug Fixes

* add SetAssemblyVersions inside build.fsx targets ([9d52c75](https://github.com/informatievlaanderen/association-registry/commit/9d52c75b2f99e7a342ef4c7a012d8b5917537c21))
* add solution info inside csproj file ([3a8a0ac](https://github.com/informatievlaanderen/association-registry/commit/3a8a0ac41a43079003cf80ba4c376cb915c16fc2))
* allow duplicate content publish output files ([8eee0cb](https://github.com/informatievlaanderen/association-registry/commit/8eee0cba4ee1fd145f1bacfe83c48a0e09f886bc))
* cleanup on package references inside test projects ([4dbd244](https://github.com/informatievlaanderen/association-registry/commit/4dbd24478db1c3bb422ae2727e2133c031bc081e))
* correct typo inside workflow file ([38a4639](https://github.com/informatievlaanderen/association-registry/commit/38a463943266935d7adb52d4d2a358bf05b8800b))
* remove solution info reference ([e703a3e](https://github.com/informatievlaanderen/association-registry/commit/e703a3e7bfb489f60f7c940ff13c12d7272e6ca1))
* typo inside workflow file ([2f73061](https://github.com/informatievlaanderen/association-registry/commit/2f7306182950a32594017288c3f33f72621d5108))
* update build.fsx which requires TimeSpan ([3ec9603](https://github.com/informatievlaanderen/association-registry/commit/3ec9603b7fb4291f8f26eb020bcabfec5b7f5498))


### Features

* add support for NuGet packaging ([0c69800](https://github.com/informatievlaanderen/association-registry/commit/0c69800bbff8a4999b013342f18135249bd2c4c4))

# [8.68.0](https://github.com/informatievlaanderen/association-registry/compare/v8.67.0...v8.68.0) (2024-02-22)


### Features

* or-2095 sync korte naam ([5788139](https://github.com/informatievlaanderen/association-registry/commit/57881391db700825eb40aa2f7af44ee7cb953712))

# [8.67.0](https://github.com/informatievlaanderen/association-registry/compare/v8.66.0...v8.67.0) (2024-02-22)


### Features

* or-2094 wijzig naam in ACM ([857d13b](https://github.com/informatievlaanderen/association-registry/commit/857d13bb816eb5a277be3bc4e03e42c30e31fb4a))

# [8.66.0](https://github.com/informatievlaanderen/association-registry/compare/v8.65.1...v8.66.0) (2024-02-22)


### Features

* or-2094 sync naam from kbo ([8c10867](https://github.com/informatievlaanderen/association-registry/commit/8c10867872c29d12f1c86272966484c0a4eb4849))

## [8.65.1](https://github.com/informatievlaanderen/association-registry/compare/v8.65.0...v8.65.1) (2024-02-22)


### Bug Fixes

* improve readability of docs ([a57b15b](https://github.com/informatievlaanderen/association-registry/commit/a57b15b22fd66cc7ded4571cff82b20972e13d71))

# [8.65.0](https://github.com/informatievlaanderen/association-registry/compare/v8.64.0...v8.65.0) (2024-02-22)


### Bug Fixes

* or-2036 fix markdown error ([5fdca8b](https://github.com/informatievlaanderen/association-registry/commit/5fdca8b090b46a1f360adc6648e661fc7c4e7e24))


### Features

* or-2093 emit event when syncKbo is successful ([f267b0b](https://github.com/informatievlaanderen/association-registry/commit/f267b0bae5817fc251d0db8d9cb140d2c2e753a4))

# [8.64.0](https://github.com/informatievlaanderen/association-registry/compare/v8.63.0...v8.64.0) (2024-02-21)


### Features

* or-2038 fix naming for sort ([33228ff](https://github.com/informatievlaanderen/association-registry/commit/33228ff54fff8a85e31e99d54805093afa4c6575))

# [8.63.0](https://github.com/informatievlaanderen/association-registry/compare/v8.62.0...v8.63.0) (2024-02-21)


### Features

* or-2038 simplify rebuild to ensure mapping is updated correctly ([873fcbe](https://github.com/informatievlaanderen/association-registry/commit/873fcbeb14982a751a83c8f51521fb94d1ea88ef))

# [8.62.0](https://github.com/informatievlaanderen/association-registry/compare/v8.61.1...v8.62.0) (2024-02-21)


### Features

* or-2072 allow uppercase socialmedia ([10f1f99](https://github.com/informatievlaanderen/association-registry/commit/10f1f99f5dc91bf463f4f1534ecfc1c078db8001))

## [8.61.1](https://github.com/informatievlaanderen/association-registry/compare/v8.61.0...v8.61.1) (2024-02-20)


### Bug Fixes

* or-1282 remove dependency on vCode for hoofdactiviteiten in beheer detail ([1639d70](https://github.com/informatievlaanderen/association-registry/commit/1639d70f89e187a5a6ab863a61f9e4de2d7d9b00))

# [8.61.0](https://github.com/informatievlaanderen/association-registry/compare/v8.60.0...v8.61.0) (2024-02-20)


### Features

* or-2038 add sorting on beheer zoeken ([5823d69](https://github.com/informatievlaanderen/association-registry/commit/5823d691202bff7acc4fe447775482126ee48061))
* or-2038 add trim filter ([f13c5c9](https://github.com/informatievlaanderen/association-registry/commit/f13c5c94673d9e895bc6e9ffba37545e26ecb4be))

# [8.60.0](https://github.com/informatievlaanderen/association-registry/compare/v8.59.0...v8.60.0) (2024-02-20)


### Features

* or-2072 make website case insencitive ([6d6c668](https://github.com/informatievlaanderen/association-registry/commit/6d6c668ce909c4998333bb73acdd13891f75a423))
* or-2112 trim spaces when sorting in publiek zoek ([b7d686a](https://github.com/informatievlaanderen/association-registry/commit/b7d686a223890f2bdcc1caa9121007acb31800a9))

# [8.59.0](https://github.com/informatievlaanderen/association-registry/compare/v8.58.1...v8.59.0) (2024-02-09)


### Bug Fixes

* or-1282 bug introduced by reverting loactieType to string ([2784f95](https://github.com/informatievlaanderen/association-registry/commit/2784f95b9fa74bf067daff046c0d579a8d9d4ce6))


### Features

* or-1282 copy jsonld-context to all files ([842948f](https://github.com/informatievlaanderen/association-registry/commit/842948fc43cf07fb78fde8e5c85f5d0ea88a6f7f))
* or-1282 remove id from vereniging ([e7e5cc2](https://github.com/informatievlaanderen/association-registry/commit/e7e5cc2809e8ea6e381b390f3b4f2bc49123d7e5))
* or-1282 update JsonLd context file ([91005fb](https://github.com/informatievlaanderen/association-registry/commit/91005fb24c4047cfbda1c9baf275737b8098bdd3))

## [8.58.1](https://github.com/informatievlaanderen/association-registry/compare/v8.58.0...v8.58.1) (2024-02-09)


### Bug Fixes

* or-1282 override CreateWithIdValue ([6d6aa1d](https://github.com/informatievlaanderen/association-registry/commit/6d6aa1d1d3706422403af41804a12141b490ce47))

# [8.58.0](https://github.com/informatievlaanderen/association-registry/compare/v8.57.0...v8.58.0) (2024-02-08)


### Features

* or-1282 revert LocatieType to string ([a08df29](https://github.com/informatievlaanderen/association-registry/commit/a08df29a217bc6b00319fe3aec124033d6767f00))

# [8.57.0](https://github.com/informatievlaanderen/association-registry/compare/v8.56.0...v8.57.0) (2024-02-07)


### Bug Fixes

* email regular expression fine tuning ([3e6185d](https://github.com/informatievlaanderen/association-registry/commit/3e6185d3c85e3e20cff9d356f78d9523422efcf8))
* or-2088 replace email validation regular expression to be less restrictive ([3ffdb49](https://github.com/informatievlaanderen/association-registry/commit/3ffdb49fbd34ef035d9351986cefea737fbba50e))


### Features

* or-1282 update beheer zoeken ([f1cd64f](https://github.com/informatievlaanderen/association-registry/commit/f1cd64f1d4b25de3ac5cf8d9501024437dae3dd8))
* or-1282 update publiek detail ([c31db4d](https://github.com/informatievlaanderen/association-registry/commit/c31db4de834bbe6118ab5c6ca75d8030973b1a9f))
* or-1282 update publiek zoeken ([e2bc503](https://github.com/informatievlaanderen/association-registry/commit/e2bc50327d4744b506fb92f08542bdb2fc7b878e))

# [8.56.0](https://github.com/informatievlaanderen/association-registry/compare/v8.55.3...v8.56.0) (2024-02-05)


### Features

* or-2067 allow KBO in oprichting ([0386cda](https://github.com/informatievlaanderen/association-registry/commit/0386cda6c40444ad9275fab3c39cd54a105e3ea5))

## [8.55.3](https://github.com/informatievlaanderen/association-registry/compare/v8.55.2...v8.55.3) (2024-02-05)


### Bug Fixes

* use fixed version for polling action inside github actions ([578dfd7](https://github.com/informatievlaanderen/association-registry/commit/578dfd7e34148afe905231c11ebb09d5a5991811))

## [8.55.2](https://github.com/informatievlaanderen/association-registry/compare/v8.55.1...v8.55.2) (2024-02-05)


### Bug Fixes

* update github actions token ([#625](https://github.com/informatievlaanderen/association-registry/issues/625)) ([2fbd051](https://github.com/informatievlaanderen/association-registry/commit/2fbd051b165732b1fe80d5af6a0838d258837256))

## [8.55.1](https://github.com/informatievlaanderen/association-registry/compare/v8.55.0...v8.55.1) (2024-02-05)


### Bug Fixes

* update workflow for main ([1929764](https://github.com/informatievlaanderen/association-registry/commit/19297643c7c5dfe6c470b88f9f1247c610c4f890))

# [8.55.0](https://github.com/informatievlaanderen/association-registry/compare/v8.54.1...v8.55.0) (2024-02-05)


### Features

* OR-1282 implementation for JSON-LD ([#621](https://github.com/informatievlaanderen/association-registry/issues/621)) ([3251370](https://github.com/informatievlaanderen/association-registry/commit/3251370a373276df2a79c72a830daa06cf6c68fa))

## [8.54.1](https://github.com/informatievlaanderen/association-registry/compare/v8.54.0...v8.54.1) (2024-02-05)


### Bug Fixes

* or-1282 retry semantic release ([#620](https://github.com/informatievlaanderen/association-registry/issues/620)) ([393c158](https://github.com/informatievlaanderen/association-registry/commit/393c158f0aa82e85ec55f2dde0692130f05b61cd))

# [8.54.0](https://github.com/informatievlaanderen/association-registry/compare/v8.53.3...v8.54.0) (2024-02-05)


### Features

* OR-1282 implementation for JSON-LD ([#619](https://github.com/informatievlaanderen/association-registry/issues/619)) ([b701d70](https://github.com/informatievlaanderen/association-registry/commit/b701d70330adb38fbdf664b3da2b18d2b71cc072))

## [8.53.3](https://github.com/informatievlaanderen/association-registry/compare/v8.53.2...v8.53.3) (2024-01-29)


### Bug Fixes

* add custom headers to activity for logging ([3a22c63](https://github.com/informatievlaanderen/association-registry/commit/3a22c63e1cc35dd7b1a486776bd37df872cae6c3))

## [8.53.2](https://github.com/informatievlaanderen/association-registry/compare/v8.53.1...v8.53.2) (2024-01-29)


### Bug Fixes

* add custom header names ([3483dea](https://github.com/informatievlaanderen/association-registry/commit/3483dea123afdb4b70655cea6e0154a6f238ac82))

## [8.53.1](https://github.com/informatievlaanderen/association-registry/compare/v8.53.0...v8.53.1) (2024-01-26)


### Bug Fixes

* add forward endpoint for duplicate detection ([7f32452](https://github.com/informatievlaanderen/association-registry/commit/7f32452f9a86e119145debea71077658538ad549))
* or-1349 add duplicate detection rebuild capability ([e807b58](https://github.com/informatievlaanderen/association-registry/commit/e807b5820284aff3758733728c9a1a2448cfa4b0))

# [8.53.0](https://github.com/informatievlaanderen/association-registry/compare/v8.52.0...v8.53.0) (2024-01-26)


### Features

* or-2073 rework facets to work with mapping ([302ab98](https://github.com/informatievlaanderen/association-registry/commit/302ab98dbe54c998ccb4bd853b9a69d38bfa6649))

# [8.52.0](https://github.com/informatievlaanderen/association-registry/compare/v8.51.0...v8.52.0) (2024-01-25)


### Features

* or-1349 split duplicate detection ([#616](https://github.com/informatievlaanderen/association-registry/issues/616)) ([8595bb8](https://github.com/informatievlaanderen/association-registry/commit/8595bb8a07ecdfa6773b8642c5e41a6e3d0d8377))

# [8.51.0](https://github.com/informatievlaanderen/association-registry/compare/v8.50.2...v8.51.0) (2024-01-25)


### Features

* or-1976 normalize facets ([f966ce8](https://github.com/informatievlaanderen/association-registry/commit/f966ce8be9d1a85d468f466bddc29049a8341df6))

## [8.50.2](https://github.com/informatievlaanderen/association-registry/compare/v8.50.1...v8.50.2) (2024-01-24)


### Bug Fixes

* or-1349 archive afdelingen ([7c1bbb7](https://github.com/informatievlaanderen/association-registry/commit/7c1bbb7bf3213d1784b49ed756a1e136630279cb))
* or-1349 don't use bus ([cb3b758](https://github.com/informatievlaanderen/association-registry/commit/cb3b7584beb7730af8076072f67a33bcf2e7ff09))

## [8.50.1](https://github.com/informatievlaanderen/association-registry/compare/v8.50.0...v8.50.1) (2024-01-24)


### Bug Fixes

* or-1349 wait, stop, start for rebuilding ([09cfe08](https://github.com/informatievlaanderen/association-registry/commit/09cfe083290eb86b25978bd563db7316e8b8a0b7))

# [8.50.0](https://github.com/informatievlaanderen/association-registry/compare/v8.49.0...v8.50.0) (2024-01-24)


### Features

* or-1349 add stop-start shards ([5d183fd](https://github.com/informatievlaanderen/association-registry/commit/5d183fdf36e669fb0609fe14f7b4b0bfadc42273))

# [8.49.0](https://github.com/informatievlaanderen/association-registry/compare/v8.48.0...v8.49.0) (2024-01-24)


### Features

* or-1349 add rebuild all publiek projections ([39c9eb2](https://github.com/informatievlaanderen/association-registry/commit/39c9eb232274cd621773105a48b18e35024e5568))
* or-1349 restart elastic deamon after rebuild ([9029fbe](https://github.com/informatievlaanderen/association-registry/commit/9029fbedd46b0be26428f1ce2bf4e2a83ac9dd11))

# [8.48.0](https://github.com/informatievlaanderen/association-registry/compare/v8.47.0...v8.48.0) (2024-01-24)


### Bug Fixes

* or-1349 typo ([bbae5e5](https://github.com/informatievlaanderen/association-registry/commit/bbae5e537a30285e62a8d7d5e8c5f93a827e3230))


### Features

* or-1349 add acm rebuild endpoint ([5f44a5b](https://github.com/informatievlaanderen/association-registry/commit/5f44a5b46215a329ae378e72f207bab63c7c1dde))
* or-1349 add comment in ProjectionEndpointExtensions.cs ([c3c6d51](https://github.com/informatievlaanderen/association-registry/commit/c3c6d51306a1aee653d6dff33bb9835597fc5da6))
* or-1349 add configurable timeout to rebuilds ([bf66083](https://github.com/informatievlaanderen/association-registry/commit/bf660839251514f1b62e9608c9a2043e64d97c7b))
* or-1349 disable rebuild endpoints for ACM ([886e79e](https://github.com/informatievlaanderen/association-registry/commit/886e79e1ac30d6378b7a62df25f59924fb725b81))

# [8.47.0](https://github.com/informatievlaanderen/association-registry/compare/v8.46.0...v8.47.0) (2024-01-24)


### Features

* or-1976 remove dots and accents for publiek zoek ([fd8af2e](https://github.com/informatievlaanderen/association-registry/commit/fd8af2edfd88d2d9015b90e752d566b6fde3163a))
* or-1976 remove stopwords from query ([7d820a2](https://github.com/informatievlaanderen/association-registry/commit/7d820a2ae0477a1f61b7a500abe54985203ad099))

# [8.46.0](https://github.com/informatievlaanderen/association-registry/compare/v8.45.0...v8.46.0) (2024-01-23)


### Features

* or-2061 add korte beschrijving als veld in publiek zoeken ([#606](https://github.com/informatievlaanderen/association-registry/issues/606)) ([f519a43](https://github.com/informatievlaanderen/association-registry/commit/f519a43e0532ee54e70909f77b46d02f3a4c382b))

# [8.45.0](https://github.com/informatievlaanderen/association-registry/compare/v8.44.0...v8.45.0) (2024-01-23)


### Features

* or-1976 cleanup code ([303ecde](https://github.com/informatievlaanderen/association-registry/commit/303ecdeeda4721626c8c8fc7ab41076ac10a8781))
* or-1976 fix failing test ([7778a7f](https://github.com/informatievlaanderen/association-registry/commit/7778a7f2fd53275f7cce8e90cb98debeb10cc0db))
* or-1976 voeg normalizer toe aan Ãpubliek zoeken ([0281360](https://github.com/informatievlaanderen/association-registry/commit/02813608686324c8c17127ec4f92128dcbb62239))

# [8.44.0](https://github.com/informatievlaanderen/association-registry/compare/v8.43.1...v8.44.0) (2024-01-22)


### Features

* or-1349 make rebuilds work in background ([b4b1a18](https://github.com/informatievlaanderen/association-registry/commit/b4b1a18643a9543b49257c20da442513c54fcf7f))

## [8.43.1](https://github.com/informatievlaanderen/association-registry/compare/v8.43.0...v8.43.1) (2024-01-22)


### Reverts

* Revert "feat: or-1282 jsonLd for publiek detail" ([abda924](https://github.com/informatievlaanderen/association-registry/commit/abda924324bb5ea732a6050192e3a4450cffa440))
* Revert "feat: or-1282 add jsonld for beheer detail" ([3124000](https://github.com/informatievlaanderen/association-registry/commit/3124000be56cf7ea7653b858376a486ec00c98b6))
* Revert "feat: or-1282 jsonld for beheer zoeken" ([a397de4](https://github.com/informatievlaanderen/association-registry/commit/a397de4c697705cc7de08e48571864035fcf8c96))
* Revert "feat: or-1282 add jsonLd for publiek zoeken" ([eb8ebc4](https://github.com/informatievlaanderen/association-registry/commit/eb8ebc4337dd4265528ba8bebe37c2aa64f12bba))

# [8.43.0](https://github.com/informatievlaanderen/association-registry/compare/v8.42.4...v8.43.0) (2024-01-19)


### Features

* or-1282 add jsonld for beheer detail ([a817f75](https://github.com/informatievlaanderen/association-registry/commit/a817f75df0a5765ec3b1e8f05c9ab71b7d5ec680))
* or-1282 add jsonLd for publiek zoeken ([9a6b342](https://github.com/informatievlaanderen/association-registry/commit/9a6b342f422a0738c8ed411a120c989c6d17e297))
* or-1282 jsonld for beheer zoeken ([cc3488d](https://github.com/informatievlaanderen/association-registry/commit/cc3488d2dd944fdb74da8e1ca020107b7d01e19c))
* or-1282 jsonLd for publiek detail ([d35f398](https://github.com/informatievlaanderen/association-registry/commit/d35f3985e040482d78025cb85d57174357a0fcfe))

## [8.42.4](https://github.com/informatievlaanderen/association-registry/compare/v8.42.3...v8.42.4) (2024-01-18)


### Bug Fixes

* OR-2058 reverse condition on duplicate detection for IsDeleted ([5e09a71](https://github.com/informatievlaanderen/association-registry/commit/5e09a714531dc13f1d5fceea0130ad5d5b0d9604))

## [8.42.3](https://github.com/informatievlaanderen/association-registry/compare/v8.42.2...v8.42.3) (2024-01-17)


### Bug Fixes

* or-2058 fix isVerwijder condition in beheer zoeken query ([9bed3e3](https://github.com/informatievlaanderen/association-registry/commit/9bed3e37a3d7ac4b9586914df4aa785b8c9d304c))
* OR-2058 update Magda test ([e1a0dc1](https://github.com/informatievlaanderen/association-registry/commit/e1a0dc1cca7157d808805272c8729270c578b655))

## [8.42.2](https://github.com/informatievlaanderen/association-registry/compare/v8.42.1...v8.42.2) (2024-01-16)


### Bug Fixes

* or-1217 change validation message for association deleted ([35f6b56](https://github.com/informatievlaanderen/association-registry/commit/35f6b56be20d03bd6f5a75ef8431d676198e05ba))
* reverted build.fsx file ([438fce5](https://github.com/informatievlaanderen/association-registry/commit/438fce5bb0ed999203ae92e8d9722ba672bc603c))
* solution wide reformat and cleanup ([e029db8](https://github.com/informatievlaanderen/association-registry/commit/e029db850ee8b391854e6a9f8f570bd31d6fbfe8))

## [8.42.1](https://github.com/informatievlaanderen/association-registry/compare/v8.42.0...v8.42.1) (2024-01-13)


### Bug Fixes

* use hotcold and retry mechanism ([0d6e522](https://github.com/informatievlaanderen/association-registry/commit/0d6e522f2702659be8abaf14f45ce0219eeb2a65))

# [8.42.0](https://github.com/informatievlaanderen/association-registry/compare/v8.41.0...v8.42.0) (2024-01-12)


### Bug Fixes

* OR-1217 update expected exception message ([b5e2797](https://github.com/informatievlaanderen/association-registry/commit/b5e2797eabbd8ad0ff38286aaefc33ff7a0e11e9))


### Features

* OR-1217 allow vereniging to be removed and block further updates ([ba71ce6](https://github.com/informatievlaanderen/association-registry/commit/ba71ce60076d334264e0e5a14555a9116f11bac3))

# [8.41.0](https://github.com/informatievlaanderen/association-registry/compare/v8.40.0...v8.41.0) (2024-01-11)


### Bug Fixes

* or-2035 add more fields to check for html ([692f1f1](https://github.com/informatievlaanderen/association-registry/commit/692f1f1c622d7622b396f1af5608285417c6b541))
* or-2035 fix registreer request, check extra field in validationproblemdetails ([099da7c](https://github.com/informatievlaanderen/association-registry/commit/099da7c4b3a87932adba99ada71202f85c950149))
* OR-2035 recursively apply validation rules for requests and invalidate html fields ([cd8c545](https://github.com/informatievlaanderen/association-registry/commit/cd8c5450fd1f681cc85a23e57143fef6f4da7ac6))
* remove middleware and generic rulebuilder with rulefor and ruleforeach in respective validators ([d25ef42](https://github.com/informatievlaanderen/association-registry/commit/d25ef42e06f811149c84a5b159dab275235de127))


### Features

* OR-2035 add more tests for string and string[] ([b2274ba](https://github.com/informatievlaanderen/association-registry/commit/b2274bab885c74e8f2a393fa38b22d5892ee4d0b))
* or-2035 remove HtmlSanitizer ([709f6e8](https://github.com/informatievlaanderen/association-registry/commit/709f6e870ef5a90f6c6de8b5d6f814504739b667))
* or-2035 wip: add property name to prevent exception ([c77601a](https://github.com/informatievlaanderen/association-registry/commit/c77601ac20dc865093e4091bcebe872ae069f06f))
* or-2035 wip: add seq ([ac4024c](https://github.com/informatievlaanderen/association-registry/commit/ac4024cf412be8f690e58e8df499b23e3fceb2aa))
* or-2035 wip: block html ([c21a120](https://github.com/informatievlaanderen/association-registry/commit/c21a1204f374554cad0234e24ef40414b2f7024d))
* or-2035 wip: block html through attributes ([c21ad1a](https://github.com/informatievlaanderen/association-registry/commit/c21ad1a0863465f91f878de6ea6b7ff688aaf9da))

# [8.40.0](https://github.com/informatievlaanderen/association-registry/compare/v8.39.0...v8.40.0) (2023-12-20)


### Features

* or-2013 add initiator to otel tracing via middleware ([95a1dc1](https://github.com/informatievlaanderen/association-registry/commit/95a1dc12c6e93d250883c8000a8edb6a1a729164))

# [8.39.0](https://github.com/informatievlaanderen/association-registry/compare/v8.38.0...v8.39.0) (2023-12-20)


### Features

* or-2013 add correlationId to session ([6f388fe](https://github.com/informatievlaanderen/association-registry/commit/6f388fea0dafa21aa905278fea1483e76dd298a7))
* or-2013 add initiator to otel tracing ([1e30b81](https://github.com/informatievlaanderen/association-registry/commit/1e30b81033cd90feaf7765ce83e51cb9fe0084b8))
* or-2013 use lightweight session io obsolete method ([29ee136](https://github.com/informatievlaanderen/association-registry/commit/29ee136e752f14d296cfd1331c1e56a386293b46))

# [8.38.0](https://github.com/informatievlaanderen/association-registry/compare/v8.37.0...v8.38.0) (2023-12-20)


### Features

* or-2006 make kbo numbers unique in tests; fix vlk; ([cb8f541](https://github.com/informatievlaanderen/association-registry/commit/cb8f541872f476839af644dd9cdb21521405c910))
* or-2006 simple solution for or-2006 ([4f49efe](https://github.com/informatievlaanderen/association-registry/commit/4f49efe6909e922e979f8f4d18c973d7a8429da4))

# [8.37.0](https://github.com/informatievlaanderen/association-registry/compare/v8.36.1...v8.37.0) (2023-12-18)


### Features

* or-1834 wip instrumentation ([2fe7c1a](https://github.com/informatievlaanderen/association-registry/commit/2fe7c1ab4f6d2697d134797be3e6883b413ed95c))
* or-1834-metrics ([5e997c1](https://github.com/informatievlaanderen/association-registry/commit/5e997c1943f64c558396ddb60afcd904ee2adcb7))
* replace otel with example and ignore it ([63ea653](https://github.com/informatievlaanderen/association-registry/commit/63ea65371476f0c605fc1b3f2fd3a3e761cf19bc))

## [8.36.1](https://github.com/informatievlaanderen/association-registry/compare/v8.36.0...v8.36.1) (2023-12-15)


### Bug Fixes

* re-add obsolete afdeling event ([6bb703c](https://github.com/informatievlaanderen/association-registry/commit/6bb703ca4ad53a3bc53afb6dd37ff0061d0d0ed2))

# [8.36.0](https://github.com/informatievlaanderen/association-registry/compare/v8.35.0...v8.36.0) (2023-12-15)


### Bug Fixes

* OR-1349 add mapping to sln ([23846c5](https://github.com/informatievlaanderen/association-registry/commit/23846c55316890b044041c8c00a99d293849a5aa))
* OR-1349 remove folder from csproj ([5cc06a4](https://github.com/informatievlaanderen/association-registry/commit/5cc06a4a35203e00fe36ae308f41a8ce7c12c34a))


### Features

* or-1349 add security; delete views on rebuild ([66ca427](https://github.com/informatievlaanderen/association-registry/commit/66ca427239450888d6894962c5cffb430c0fc516))

# [8.35.0](https://github.com/informatievlaanderen/association-registry/compare/v8.34.1...v8.35.0) (2023-12-14)


### Bug Fixes

* OR-1349 use asynchronous index creator ([84f7b47](https://github.com/informatievlaanderen/association-registry/commit/84f7b47a8c8d8aba148a526762b7ec781e09cf2a))


### Features

* OR-1349 add projections status endpoint and rebuild endpoints which remain undocumented in swagger ([3b9e073](https://github.com/informatievlaanderen/association-registry/commit/3b9e073d639037434e2ee0fdfa5da6f9fd88541b))
* or-1349 add rebuild en status endpoints for projections ([debae61](https://github.com/informatievlaanderen/association-registry/commit/debae6184163d38ba57e57824bd9d084e651098b))
* or-1349 stop elastic projection shard before removing indices ([fec4c52](https://github.com/informatievlaanderen/association-registry/commit/fec4c52a0d02a5e366ef4d9bffaad1b70a026a7d))

## [8.34.1](https://github.com/informatievlaanderen/association-registry/compare/v8.34.0...v8.34.1) (2023-12-12)


### Bug Fixes

* update nightly build in sync with main workflow ([a863115](https://github.com/informatievlaanderen/association-registry/commit/a86311508a0d935e9bf98aa7a32028b3ba3d0928))

# [8.34.0](https://github.com/informatievlaanderen/association-registry/compare/v8.33.0...v8.34.0) (2023-12-11)


### Features

* or-2008 remove afdeling ([50c0b08](https://github.com/informatievlaanderen/association-registry/commit/50c0b084715f6738650ed8995b356e1aa782446c))
* or-2008 remove afdeling relatie ([530523e](https://github.com/informatievlaanderen/association-registry/commit/530523e7b8a0bc64c80121bdbdc211c4f6707bcb))
* remove aws folder ([f1f315d](https://github.com/informatievlaanderen/association-registry/commit/f1f315d89bbebf816276864f36029ea168b34e85))

# [8.33.0](https://github.com/informatievlaanderen/association-registry/compare/v8.32.5...v8.33.0) (2023-12-11)


### Features

* add default sorting on VCode for beheer zoeken ([380988a](https://github.com/informatievlaanderen/association-registry/commit/380988a38997b6c6c524014f4c22a2400e6393b2))
* or-2012 do not load temporary vertegenwoordigers on production ([935b7a7](https://github.com/informatievlaanderen/association-registry/commit/935b7a7e3861477c97f515b7ca309377ed6dd5d3))

## [8.32.5](https://github.com/informatievlaanderen/association-registry/compare/v8.32.4...v8.32.5) (2023-12-11)


### Bug Fixes

* 0R-2009 use correct secrets for IK4 environment ([f719243](https://github.com/informatievlaanderen/association-registry/commit/f719243e0a0802c992d449f2070794a22106d197))
* or-2009 remove override of docker registry ([e94c4de](https://github.com/informatievlaanderen/association-registry/commit/e94c4de76e2e0c2f04026d78d91be62f7c2a1899))
* or-2009 use correct registry ([eb9835b](https://github.com/informatievlaanderen/association-registry/commit/eb9835b0b6052843ce39dc203eecce251de1ddb5))
* or-2009 use correct registry everywhere ([acf083f](https://github.com/informatievlaanderen/association-registry/commit/acf083fa009c0367afc939fda2c15f8055182835))

## [8.32.4](https://github.com/informatievlaanderen/association-registry/compare/v8.32.3...v8.32.4) (2023-12-11)


### Bug Fixes

* OR-2009 cleanup file names and image names ([acc2ccc](https://github.com/informatievlaanderen/association-registry/commit/acc2cccd8776b6e348a3f16bdbb3e5465704fcf8))
* OR-2009 open System(.io) ([b652327](https://github.com/informatievlaanderen/association-registry/commit/b65232777ab1341a284fa1ab912112fe74b86599))
* OR-2009 replace magda test data ([4b8b402](https://github.com/informatievlaanderen/association-registry/commit/4b8b40219fc98205bccac661f09a9cc0eca3f0e8))
* OR-2009 update build.fsx with updated containerize ([72f1377](https://github.com/informatievlaanderen/association-registry/commit/72f13772675cdb1eb352f84e1aa1ab923275d086))

## [8.32.3](https://github.com/informatievlaanderen/association-registry/compare/v8.32.2...v8.32.3) (2023-12-11)


### Bug Fixes

* OR-2009 remove non-IK4 workflows ([069dfa0](https://github.com/informatievlaanderen/association-registry/commit/069dfa0c2d56e643c1d3f973f63f5cb03a2d7d6d))

## [8.32.2](https://github.com/informatievlaanderen/association-registry/compare/v8.32.1...v8.32.2) (2023-12-07)


### Bug Fixes

* or-2006 add extra duplicate check closer to persisting event ([9d69705](https://github.com/informatievlaanderen/association-registry/commit/9d69705a71716d36ae402c1a39009e1419be2b86))

## [8.32.1](https://github.com/informatievlaanderen/association-registry/compare/v8.32.0...v8.32.1) (2023-12-07)


### Bug Fixes

* OR-2007 prevent 'no set method' exception with xml serialization ([cb62c64](https://github.com/informatievlaanderen/association-registry/commit/cb62c647d9eeed1cd1dd874bf3d5de3122bc158d))

# [8.32.0](https://github.com/informatievlaanderen/association-registry/compare/v8.31.1...v8.32.0) (2023-12-05)


### Bug Fixes

* temp change of magda geefonderneming backend values ([73d5cc7](https://github.com/informatievlaanderen/association-registry/commit/73d5cc7d0b09bf8c82d6c951f0ae2fa7c62a7bcc))


### Features

* add more logs for magda geefonderneming ([5ef5bbb](https://github.com/informatievlaanderen/association-registry/commit/5ef5bbb7c6ee8a985a0ef1d98588919051288dad))

## [8.31.1](https://github.com/informatievlaanderen/association-registry/compare/v8.31.0...v8.31.1) (2023-12-05)


### Bug Fixes

* add logging of magda response when not successful ([aa0273f](https://github.com/informatievlaanderen/association-registry/commit/aa0273f67303dca87ffeb833f6b1c839f29cebe4))

# [8.31.0](https://github.com/informatievlaanderen/association-registry/compare/v8.30.0...v8.31.0) (2023-12-05)


### Bug Fixes

* OR-1972 add location from KBO after registration of association ([72f1e68](https://github.com/informatievlaanderen/association-registry/commit/72f1e68028044b60a6dfa8862e7ddaa7ae56f568))


### Features

* or-1972 do not return gestopte verenigingen in duplicatedetaction ([40cd6af](https://github.com/informatievlaanderen/association-registry/commit/40cd6afcac903ad76f5295ec6f1c4591237f2469))
* or-1972 extract duplicate query into methods ([016f042](https://github.com/informatievlaanderen/association-registry/commit/016f0421fdff1329449b6359644db6ebad7463a7))
* or-1972 ignor IsPrimair when comparing locaties ([b28e033](https://github.com/informatievlaanderen/association-registry/commit/b28e033412c4ba741c550257181995a4529dae48))
* or-1972 revert to previous query, but improved ([22818b9](https://github.com/informatievlaanderen/association-registry/commit/22818b9ce8fd166d68af5e7bb5aa8b6101a522c9))

# [8.30.0](https://github.com/informatievlaanderen/association-registry/compare/v8.29.1...v8.30.0) (2023-12-04)


### Features

* or-1990 rename hoofdactiviteiten.beschrijving to naam in publiek zoeken and hoofdactiviteiten endpoint ([b7162cd](https://github.com/informatievlaanderen/association-registry/commit/b7162cd1736523e549e61fa7a2e8ef6d34a2eef7))

## [8.29.1](https://github.com/informatievlaanderen/association-registry/compare/v8.29.0...v8.29.1) (2023-12-01)


### Bug Fixes

* test op nightly ([0e364b0](https://github.com/informatievlaanderen/association-registry/commit/0e364b0f6cee12a1ef48a9ac502fd70f63006df6))

# [8.29.0](https://github.com/informatievlaanderen/association-registry/compare/v8.28.1...v8.29.0) (2023-11-29)


### Features

* or-2003 rename type->verenigingstype beschrijving->naam in duplicatedetectionResponse ([2c42012](https://github.com/informatievlaanderen/association-registry/commit/2c420129210b032f373b03083c22439c03991701))

## [8.28.1](https://github.com/informatievlaanderen/association-registry/compare/v8.28.0...v8.28.1) (2023-11-29)


### Bug Fixes

* make testname more unique ([2a07fa0](https://github.com/informatievlaanderen/association-registry/commit/2a07fa008dec94d56c514e8df4bbc0d7625d2114))

# [8.28.0](https://github.com/informatievlaanderen/association-registry/compare/v8.27.0...v8.28.0) (2023-11-28)


### Features

* OR-1992 rename contactgegeven.type to contactgegeven.contactgegeventype ([b88da64](https://github.com/informatievlaanderen/association-registry/commit/b88da64b797eaaa5e7758c5d819347c291321631))
* OR-1993 rename relatie.type to relatie.relatietype ([36535e4](https://github.com/informatievlaanderen/association-registry/commit/36535e404045a715ef233cfb74b9247026cb5f98))

# [8.27.0](https://github.com/informatievlaanderen/association-registry/compare/v8.26.0...v8.27.0) (2023-11-27)


### Bug Fixes

* remove empty workflow ([1f9fd40](https://github.com/informatievlaanderen/association-registry/commit/1f9fd40ff30094496cbd14d6b7c726b50743e6fa))


### Features

* or-1972 add generic logger ([6714e67](https://github.com/informatievlaanderen/association-registry/commit/6714e6794d635f272c3ccf3e368374343e1db875))
* or-1972 add logging when 400 from ES ([01f1f54](https://github.com/informatievlaanderen/association-registry/commit/01f1f54272bb505dfb76fd518313ec9b5749d30c))
* or-1972 replace dots and underscores ([e42c396](https://github.com/informatievlaanderen/association-registry/commit/e42c39635e4a07a1a297f7211d4e9af26e2f45d3))

# [8.26.0](https://github.com/informatievlaanderen/association-registry/compare/v8.25.0...v8.26.0) (2023-11-27)


### Features

* OR-1991 rename vereniging.type to vereniging.verenigingstype and .beschrijving to .naam ([c6f189b](https://github.com/informatievlaanderen/association-registry/commit/c6f189b1ee326268240a89f5e8db8c29b47e4e58))

# [8.25.0](https://github.com/informatievlaanderen/association-registry/compare/v8.24.1...v8.25.0) (2023-11-27)


### Features

* OR-1990 rename hoofdactiviteitenVerenigingsloket.Beschrijving to .Naam ([fbf015c](https://github.com/informatievlaanderen/association-registry/commit/fbf015cb855f643782620e12c8fb969f00f29545))

## [8.24.1](https://github.com/informatievlaanderen/association-registry/compare/v8.24.0...v8.24.1) (2023-11-23)


### Bug Fixes

* OR-1972 update elastic search for duplicates ([8342130](https://github.com/informatievlaanderen/association-registry/commit/8342130815c918120218de035a2680ad8ebb3687))

# [8.24.0](https://github.com/informatievlaanderen/association-registry/compare/v8.23.2...v8.24.0) (2023-11-22)


### Features

* or-1972 do not try to find duplicates if no adres is given ([6f65928](https://github.com/informatievlaanderen/association-registry/commit/6f65928a2bdf471e175c7aa58e58c323c33be27a))
* or-1972 validate startdatum before dupplicate check ([e7c9bc5](https://github.com/informatievlaanderen/association-registry/commit/e7c9bc5804fcaa15e31b9eb700e895f87e2632b3))

## [8.23.2](https://github.com/informatievlaanderen/association-registry/compare/v8.23.1...v8.23.2) (2023-11-22)


### Bug Fixes

* added output for staging ik4 ([30c15ad](https://github.com/informatievlaanderen/association-registry/commit/30c15adfed167296096d348847cdb63e56482db9))

## [8.23.1](https://github.com/informatievlaanderen/association-registry/compare/v8.23.0...v8.23.1) (2023-11-20)


### Bug Fixes

* update workflow for staging IK4 ([f973c34](https://github.com/informatievlaanderen/association-registry/commit/f973c349a6c8b8693ca791a02ea3095f1ea115c4))

# [8.23.0](https://github.com/informatievlaanderen/association-registry/compare/v8.22.0...v8.23.0) (2023-11-20)


### Features

* or-1952 add docs for auto-register moedervereniging ([df45654](https://github.com/informatievlaanderen/association-registry/commit/df4565434222209f36615eb9d5256fa13f766783))

# [8.22.0](https://github.com/informatievlaanderen/association-registry/compare/v8.21.0...v8.22.0) (2023-11-17)


### Bug Fixes

* OR-1972 cleanup csproj files ([a99a3f9](https://github.com/informatievlaanderen/association-registry/commit/a99a3f922bf04124f6f1bf6592665f7a6b05383b))
* OR-1972 make machine appsettings optional ([5574026](https://github.com/informatievlaanderen/association-registry/commit/5574026b78a214e73d5a2dff9e34c531bd2a07ae))


### Features

* or-1972 clean up, make separate location type ([f53fb5d](https://github.com/informatievlaanderen/association-registry/commit/f53fb5d07bb0d92a231d667453f369e6741ae3df))
* or-1972 detect duplicates with foezie search ([30744f5](https://github.com/informatievlaanderen/association-registry/commit/30744f5afa73f41793d61943659ec2c462f52863))
* or-1972 first try ([c0d5984](https://github.com/informatievlaanderen/association-registry/commit/c0d5984d2754fe32dc03956c223997263706dda1))
* or-1972 fix scenario ([44634fd](https://github.com/informatievlaanderen/association-registry/commit/44634fd5ec9041d73a04af721b5b86e8dbeb5b0a))
* or-1972 set up integration test ([34d65dc](https://github.com/informatievlaanderen/association-registry/commit/34d65dcd0de6823a9ab6f48ca6131dc849e79c7a))

# [8.21.0](https://github.com/informatievlaanderen/association-registry/compare/v8.20.0...v8.21.0) (2023-11-15)


### Bug Fixes

* or-1952 fix faulty test ([cc8e76c](https://github.com/informatievlaanderen/association-registry/commit/cc8e76cb0dd497f0f7f4c693d28b657eef215950))


### Features

* or-1952 registratie Moedervereniging uit KBO when registratie afdeling ([600be4a](https://github.com/informatievlaanderen/association-registry/commit/600be4a5e6cc06466b9ff6a18a5e2b53998e99aa))

# [8.20.0](https://github.com/informatievlaanderen/association-registry/compare/v8.19.0...v8.20.0) (2023-11-15)


### Bug Fixes

* or-1759 compare case sensitive ([97cf254](https://github.com/informatievlaanderen/association-registry/commit/97cf254185c3a33f38b0bf97016674cf56e2d9b6))
* or-1759 possible solution for naamswijziging afdeling ([2f57eff](https://github.com/informatievlaanderen/association-registry/commit/2f57eff507cb94b5c765c59e40c088c9efd7ac1a))


### Features

* or-1759 add naamwerdgewijzigd to publiek detail ([1a04da2](https://github.com/informatievlaanderen/association-registry/commit/1a04da2222c905935618ac5626e4d01fa7604ab0))
* or-1759 remove redundant method ([a5ed8d8](https://github.com/informatievlaanderen/association-registry/commit/a5ed8d8ff5bc0df48a5a97022fc87ec507924568))

# [8.19.0](https://github.com/informatievlaanderen/association-registry/compare/v8.18.0...v8.19.0) (2023-11-09)


### Features

* OR-1759 add rename on related associations ([145708f](https://github.com/informatievlaanderen/association-registry/commit/145708f8337113f8a23a0f9a4b19f972ac561c92))

# [8.18.0](https://github.com/informatievlaanderen/association-registry/compare/v8.17.0...v8.18.0) (2023-11-07)


### Features

* add deploy target ([65b155a](https://github.com/informatievlaanderen/association-registry/commit/65b155a6da5dc7bdd0e6f97ada0f493b9224e98c))

# [8.17.0](https://github.com/informatievlaanderen/association-registry/compare/v8.16.0...v8.17.0) (2023-11-06)


### Features

* or-1932 use separate environment for test in CI ([466e42e](https://github.com/informatievlaanderen/association-registry/commit/466e42e241c6b25047a0c9dabf1a4a25062a71e8))
* or-1932 use separate environments ([97011c4](https://github.com/informatievlaanderen/association-registry/commit/97011c4dc2131ca232948a27cfeddd01a22b9ec6))
* or-1932 use separate environments for status url ([adfef11](https://github.com/informatievlaanderen/association-registry/commit/adfef116ad1f55554ef4e7e8a886cb60bad93c41))

# [8.16.0](https://github.com/informatievlaanderen/association-registry/compare/v8.15.0...v8.16.0) (2023-11-06)


### Features

* or-1932 add manual deploy staging script ([483a07c](https://github.com/informatievlaanderen/association-registry/commit/483a07cf234e670e95a899c8c8044fe1f4eba301))

# [8.15.0](https://github.com/informatievlaanderen/association-registry/compare/v8.14.0...v8.15.0) (2023-10-31)


### Features

* or-1965 always output ([3573337](https://github.com/informatievlaanderen/association-registry/commit/3573337f2b385a4e9ad59721f3758d351807ff1b))
* or-1965 use correct names in manual deploy ([b2a63a5](https://github.com/informatievlaanderen/association-registry/commit/b2a63a5f9ebe43fdfb5545de933ce28b3798f4d3))
* or-1965 use main branch again ([c289a9b](https://github.com/informatievlaanderen/association-registry/commit/c289a9bc98fc6ffe699fa3bb533b4027bcc3bb12))

# [8.14.0](https://github.com/informatievlaanderen/association-registry/compare/v8.13.0...v8.14.0) (2023-10-31)


### Features

* or-1965 use vr version in manual deploy ([e79bce7](https://github.com/informatievlaanderen/association-registry/commit/e79bce784cc7de6a84ca311f6396520c04ab550c))

# [8.13.0](https://github.com/informatievlaanderen/association-registry/compare/v8.12.0...v8.13.0) (2023-10-30)


### Features

* or-1965 use vr version of polling action ([9ad04ac](https://github.com/informatievlaanderen/association-registry/commit/9ad04ac952ec6f22649ad9c7d0e394c02c28ea6c))

# [8.12.0](https://github.com/informatievlaanderen/association-registry/compare/v8.11.0...v8.12.0) (2023-10-30)


### Features

* or-1965 add debug information when not able to connect to ES ([0819a9a](https://github.com/informatievlaanderen/association-registry/commit/0819a9ae4ea9817436f9fd8e2313ab5a304e507d))
* or-1965 correct names of local images ([185027c](https://github.com/informatievlaanderen/association-registry/commit/185027c5002d1e33750c2037ba24cb805b6c1d55))

# [8.11.0](https://github.com/informatievlaanderen/association-registry/compare/v8.10.0...v8.11.0) (2023-10-30)


### Features

* or-1965 deploy using correct service names ([88fe815](https://github.com/informatievlaanderen/association-registry/commit/88fe815ccc18434f872ebd4039c84749bd08c3a1))

# [8.10.0](https://github.com/informatievlaanderen/association-registry/compare/v8.9.0...v8.10.0) (2023-10-30)


### Features

* or-1965 deploy using ik4 api ([645ff37](https://github.com/informatievlaanderen/association-registry/commit/645ff372164f743415c44bc37c37fe23c7a49a77))

# [8.9.0](https://github.com/informatievlaanderen/association-registry/compare/v8.8.1...v8.9.0) (2023-10-26)


### Features

* or-1929 push images to test env (ik4) ([394b2e6](https://github.com/informatievlaanderen/association-registry/commit/394b2e69ab84f8bc96c087a3bdf1b86a4558c880))

## [8.8.1](https://github.com/informatievlaanderen/association-registry/compare/v8.8.0...v8.8.1) (2023-10-25)


### Bug Fixes

* OR-1956 add nightly build ([88f0e7f](https://github.com/informatievlaanderen/association-registry/commit/88f0e7f97d69ff98fa40ae3ac43b9fa7b5775dda))

# [8.8.0](https://github.com/informatievlaanderen/association-registry/compare/v8.7.1...v8.8.0) (2023-10-19)


### Bug Fixes

* or-1941 include devDeps for generate_token ([10119d9](https://github.com/informatievlaanderen/association-registry/commit/10119d9fb1dbc52d748a38ca09c8ebc758a1717b))
* or-1941 install npm deps ([84963dd](https://github.com/informatievlaanderen/association-registry/commit/84963dd63304c0d91733dcee094ef227559ec361))


### Features

* or-1941 use token for github hardening ([90d946f](https://github.com/informatievlaanderen/association-registry/commit/90d946f5ee75c0dbd216df11f74eac4232a2c71e))

## [8.7.1](https://github.com/informatievlaanderen/association-registry/compare/v8.7.0...v8.7.1) (2023-10-17)


### Bug Fixes

* or-1949 rm unnecessary response docs ([533fb37](https://github.com/informatievlaanderen/association-registry/commit/533fb37c326899f35af74e9e810fa77216e91367))

# [8.7.0](https://github.com/informatievlaanderen/association-registry/compare/v8.6.0...v8.7.0) (2023-10-17)


### Bug Fixes

* add good default for magda ([7c8b476](https://github.com/informatievlaanderen/association-registry/commit/7c8b4767e37f7dfab1e56e3966d235be2732f0d0))
* OR-1949 add documentation and response types ([44798a0](https://github.com/informatievlaanderen/association-registry/commit/44798a025b8f938303b934a895fc3df1db26298c))
* or-1949 unify 412 problemdetails and examples ([3c291e2](https://github.com/informatievlaanderen/association-registry/commit/3c291e2b841a20b73be8269ea34ccbd9f13ec4dd))


### Features

* OR-1949 add response detail when not found result ([fef1188](https://github.com/informatievlaanderen/association-registry/commit/fef118837334b98a5e8626e50f1b150b2af88f60))
* OR-1949 return 404 response which has detail filled in ([f6dfa50](https://github.com/informatievlaanderen/association-registry/commit/f6dfa50b2f86204086947ff83682dc451169ee6d))

# [8.6.0](https://github.com/informatievlaanderen/association-registry/compare/v8.5.0...v8.6.0) (2023-10-09)


### Features

* or-1930 insert old registry ([ee51c3e](https://github.com/informatievlaanderen/association-registry/commit/ee51c3e261f52dddc00de15d7a9d22d858b8af5f))

# [8.5.0](https://github.com/informatievlaanderen/association-registry/compare/v8.4.0...v8.5.0) (2023-10-09)


### Features

* or-1930 use new structure for docker registry ([325103a](https://github.com/informatievlaanderen/association-registry/commit/325103a6328ca46d78e19faa4a385244ded478c5))

# [8.4.0](https://github.com/informatievlaanderen/association-registry/compare/v8.3.0...v8.4.0) (2023-10-09)


### Features

* throw when missing postgres config ([a32e9b4](https://github.com/informatievlaanderen/association-registry/commit/a32e9b496b49ffa919316a0c2d9a96e56f84056d))

# [8.3.0](https://github.com/informatievlaanderen/association-registry/compare/v8.2.0...v8.3.0) (2023-10-02)


### Features

* use correct build credentials ([30d64c2](https://github.com/informatievlaanderen/association-registry/commit/30d64c2c3300cf4293c93118e713ff63fc03c750))

# [8.2.0](https://github.com/informatievlaanderen/association-registry/compare/v8.1.0...v8.2.0) (2023-10-02)


### Features

* deploy images to ik4 ecr ([9356ec6](https://github.com/informatievlaanderen/association-registry/commit/9356ec69d87404e77c64a7300913565faab1cb62))

# [8.1.0](https://github.com/informatievlaanderen/association-registry/compare/v8.0.0...v8.1.0) (2023-09-28)


### Features

* or-1926 add emtpy busnummer ([78c473c](https://github.com/informatievlaanderen/association-registry/commit/78c473c5b0b0643d0344c1ffde62ebe4989b3419))
* or-1926 remove default value from roepnaam ([984d40f](https://github.com/informatievlaanderen/association-registry/commit/984d40f2edebb1bfa6a329c3698cd6e31e06afc3))

# [8.0.0](https://github.com/informatievlaanderen/association-registry/compare/v7.40.0...v8.0.0) (2023-09-28)


### Features

* or-1925 display historiek item in zulu time ([6e93bab](https://github.com/informatievlaanderen/association-registry/commit/6e93bab7ef984ecb85a808dc063989b42d72addc))


### BREAKING CHANGES

* historiek item is now displayed in zulu format
(yyyy-MM-ddTHH:mm:ssZ).

# [7.40.0](https://github.com/informatievlaanderen/association-registry/compare/v7.39.0...v7.40.0) (2023-09-28)


### Features

* or-1927 rework projections ([f2f3508](https://github.com/informatievlaanderen/association-registry/commit/f2f350880acc3445e69d29af04390bdb4b625ec4))

# [7.39.0](https://github.com/informatievlaanderen/association-registry/compare/v7.38.0...v7.39.0) (2023-09-28)


### Features

* or-1320 clarify which fields can be used for sorting ([992339b](https://github.com/informatievlaanderen/association-registry/commit/992339b1c604f4942cd6b832e5d9213f56c9c310))
* or-1927 fix tests and cleanup ([aa9b9a4](https://github.com/informatievlaanderen/association-registry/commit/aa9b9a4dc36adb62e027cb922cd356fe9a241d0e))
* or-1927 rework projector and projections to always update version ([0957e21](https://github.com/informatievlaanderen/association-registry/commit/0957e2115c2b2eb13e711ca626b9cdc0977bb014))

# [7.38.0](https://github.com/informatievlaanderen/association-registry/compare/v7.37.0...v7.38.0) (2023-09-28)


### Features

* or-1918 remove old endpoint ([a2e1fb8](https://github.com/informatievlaanderen/association-registry/commit/a2e1fb8b91627bf16299f4bb4f8ccff815e64400))

# [7.37.0](https://github.com/informatievlaanderen/association-registry/compare/v7.36.0...v7.37.0) (2023-09-28)


### Features

* or-1926 add schema filter to remove nullables ([c38123a](https://github.com/informatievlaanderen/association-registry/commit/c38123a47ea9d78449fe590174032eb98feef670))

# [7.36.0](https://github.com/informatievlaanderen/association-registry/compare/v7.35.0...v7.36.0) (2023-09-27)


### Features

* or-1831 add mapper class ([d49a8bc](https://github.com/informatievlaanderen/association-registry/commit/d49a8bc2ab30932eeacc53cc1941d82cb952611c))
* or-1831 add template for publiek zoek met feitelijke verenigingen ([b0e012d](https://github.com/informatievlaanderen/association-registry/commit/b0e012d4654ec45edc007db1b93810588038b175))
* or-1831 make beheer detail template ([03246f8](https://github.com/informatievlaanderen/association-registry/commit/03246f814f86e690209ed67358e763e96bc39aaa))
* or-1831 make template for beheer zoek ([f4543a0](https://github.com/informatievlaanderen/association-registry/commit/f4543a08ca0c745797fee544f5d3b9c7ba7e6399))
* or-1831 make template for publiek detail ([bf1d100](https://github.com/informatievlaanderen/association-registry/commit/bf1d100e086e7c562bbf22ddf37bb178e78a89e2))
* or-1831 move templates to project root ([8c25e8b](https://github.com/informatievlaanderen/association-registry/commit/8c25e8be9f7150ea891fedcc7b5bc8274a590c2b))
* or-1831 rework tests ([f236a06](https://github.com/informatievlaanderen/association-registry/commit/f236a06cb3e512414f758bc1b244a5d0bffac68a))
* or-1831 update test for vereniging met rechtspersoonlijkheid ([b5822b2](https://github.com/informatievlaanderen/association-registry/commit/b5822b2ad2907c31c49a82d865873992693d826e))
* or-1831 use lambda for WithVereniging ([1e7cf66](https://github.com/informatievlaanderen/association-registry/commit/1e7cf66c11c1fc5235eb048402ff8797fcc83578))

# [7.35.0](https://github.com/informatievlaanderen/association-registry/compare/v7.34.0...v7.35.0) (2023-09-25)


### Features

* OR-1222 Ensure no null properties in examples ([17d1f97](https://github.com/informatievlaanderen/association-registry/commit/17d1f9768b3840708589bf9f9e5f6b242efa50b7))
* OR-1222 fix documentation line breaks ([8287a6e](https://github.com/informatievlaanderen/association-registry/commit/8287a6ec10c271108bcf87efb0e94ce4a71c8ca4))

# [7.34.0](https://github.com/informatievlaanderen/association-registry/compare/v7.33.1...v7.34.0) (2023-09-25)


### Features

* OR-1924 upgrade critter stack ([#521](https://github.com/informatievlaanderen/association-registry/issues/521)) ([f92c73a](https://github.com/informatievlaanderen/association-registry/commit/f92c73aa1ba1cc5d1976ddced1f4a5430076477f))

## [7.33.1](https://github.com/informatievlaanderen/association-registry/compare/v7.33.0...v7.33.1) (2023-09-21)

# [7.33.0](https://github.com/informatievlaanderen/association-registry/compare/v7.32.0...v7.33.0) (2023-09-21)


### Features

* or-1831 add status and kboNummer to Acm api ([4885838](https://github.com/informatievlaanderen/association-registry/commit/4885838d0ee5ad601d50af60fa9bbbcc372a6a1e))

# [7.32.0](https://github.com/informatievlaanderen/association-registry/compare/v7.31.1...v7.32.0) (2023-09-20)


### Features

* or-1222 add relaties toe publiek zoek ([8cded0b](https://github.com/informatievlaanderen/association-registry/commit/8cded0bdb40cf7454568ad6b64aebd8699b42766))
* or-1222 Make sure appendXXX calls to ES are idempotent ([c87a2b9](https://github.com/informatievlaanderen/association-registry/commit/c87a2b908a9e263a4bd031bca5ffac98c5afef70))
* or-1320 remove need to add keyword to all fields ([ff546c4](https://github.com/informatievlaanderen/association-registry/commit/ff546c4ec22c525bd7912f60d9b0ebd5f271cc2c))
* or-1320 wait for elasticsearch and throw if index cannot be created ([6105371](https://github.com/informatievlaanderen/association-registry/commit/61053717ddead9ef5fa04cc4b257f58fd4271cd8))

## [7.31.1](https://github.com/informatievlaanderen/association-registry/compare/v7.31.0...v7.31.1) (2023-09-20)


### Bug Fixes

* or-1903 place historiek in beheer folder ([c84facd](https://github.com/informatievlaanderen/association-registry/commit/c84facdbd40494850120e5db7ddd013c6062b47a))

# [7.31.0](https://github.com/informatievlaanderen/association-registry/compare/v7.30.0...v7.31.0) (2023-09-19)


### Features

* or-1320 add docs ([68fc173](https://github.com/informatievlaanderen/association-registry/commit/68fc173c541f9b8241176d571210fc9251ed1d7a))

# [7.30.0](https://github.com/informatievlaanderen/association-registry/compare/v7.29.0...v7.30.0) (2023-09-19)


### Bug Fixes

* or-1901 add new scenario for startdatum tests ([62dd930](https://github.com/informatievlaanderen/association-registry/commit/62dd930e385ba7f8b978902fd758c4bb93e85429))


### Features

* or-1320 add default sort at the end ([c25f77e](https://github.com/informatievlaanderen/association-registry/commit/c25f77e6798825738ba3420dcb808f30faf597eb))
* or-1320 add sorting on top-level and nested fields ([fb8987e](https://github.com/informatievlaanderen/association-registry/commit/fb8987e058f7925aadf9c52109cc9d4c7147970c))
* or-1320 implement more advanced sorting ([7eda81a](https://github.com/informatievlaanderen/association-registry/commit/7eda81a7e01d696243df003326834dfe5813d613))
* or-1320 LocatieId not as number ([02b40c9](https://github.com/informatievlaanderen/association-registry/commit/02b40c9f7cfee92eeb0995e97e448f39a3f70019))

# [7.29.0](https://github.com/informatievlaanderen/association-registry/compare/v7.28.0...v7.29.0) (2023-09-18)


### Features

* or-1901 add nullable to all types ([c6a31d1](https://github.com/informatievlaanderen/association-registry/commit/c6a31d1dfbf384323b5f91453c5391c3db121207))

# [7.28.0](https://github.com/informatievlaanderen/association-registry/compare/v7.27.3...v7.28.0) (2023-09-18)


### Features

* or-1903 split contexts between beheer and publiek ([465bb6b](https://github.com/informatievlaanderen/association-registry/commit/465bb6b373594d207f0b0146d9cd9d17618faa9e))

## [7.27.3](https://github.com/informatievlaanderen/association-registry/compare/v7.27.2...v7.27.3) (2023-09-15)


### Bug Fixes

* or-1885 verrijken naar wijzigen ([93e51db](https://github.com/informatievlaanderen/association-registry/commit/93e51db4c7ae5b7b8bd18e55d1a4a763f99749dc))

## [7.27.2](https://github.com/informatievlaanderen/association-registry/compare/v7.27.1...v7.27.2) (2023-09-14)


### Bug Fixes

* or-1885 replace verrijken with wijzigen ([44f8591](https://github.com/informatievlaanderen/association-registry/commit/44f8591e77a353df3b8a2eee925087a4aa4abb2d))

## [7.27.1](https://github.com/informatievlaanderen/association-registry/compare/v7.27.0...v7.27.1) (2023-09-14)


### Bug Fixes

* or-1903 update context url ([9078b03](https://github.com/informatievlaanderen/association-registry/commit/9078b03d57fe9ac8374ea47d6007111847fadce7))

# [7.27.0](https://github.com/informatievlaanderen/association-registry/compare/v7.26.0...v7.27.0) (2023-09-14)


### Features

* or-1914 Add newsletter url to public api docs ([3875cd7](https://github.com/informatievlaanderen/association-registry/commit/3875cd7f72387ea8243c78e3c573294f82cb26c3))

# [7.26.0](https://github.com/informatievlaanderen/association-registry/compare/v7.25.0...v7.26.0) (2023-09-14)


### Features

* or-1902 Remove hoofdactiviteiten endpoint from admin api ([6a86390](https://github.com/informatievlaanderen/association-registry/commit/6a8639050d45758d14933c7b0039830cf19c213e))
* or-1903 Remove context endpoint from admin api ([65189b0](https://github.com/informatievlaanderen/association-registry/commit/65189b0b120d21d3073cd8ea7fbaf6f2d38bee5e))

# [7.25.0](https://github.com/informatievlaanderen/association-registry/compare/v7.24.4...v7.25.0) (2023-09-14)


### Features

* or-1904 add duplicate endpoint registreer feitelijke vereinging ([59a6307](https://github.com/informatievlaanderen/association-registry/commit/59a630705e64b3992edaba85db260e9c243813f6))

## [7.24.4](https://github.com/informatievlaanderen/association-registry/compare/v7.24.3...v7.24.4) (2023-09-13)


### Bug Fixes

* or-1908 use Swagger.Create ([60a60b7](https://github.com/informatievlaanderen/association-registry/commit/60a60b76c6fec74c809c72b9aadfd389e856f208))

## [7.24.3](https://github.com/informatievlaanderen/association-registry/compare/v7.24.2...v7.24.3) (2023-09-13)


### Bug Fixes

* or-1908 add custom annotation for Produces and Consumes Json ([b611171](https://github.com/informatievlaanderen/association-registry/commit/b6111713468f2dc33c83b6854266cfc0381ad0f1))

## [7.24.2](https://github.com/informatievlaanderen/association-registry/compare/v7.24.1...v7.24.2) (2023-09-13)


### Bug Fixes

* or-1900 fix errormessage for telefoonnummer ([067ddf6](https://github.com/informatievlaanderen/association-registry/commit/067ddf67a2be6378252e68d21f4f4333543380a2))
* or-1905 fix maatschappelijkezetelCannotBeRemoved ([8d944e3](https://github.com/informatievlaanderen/association-registry/commit/8d944e3a111c8b2d04eabf3e4a5939cd17fde497))

## [7.24.1](https://github.com/informatievlaanderen/association-registry/compare/v7.24.0...v7.24.1) (2023-09-13)


### Bug Fixes

* or-1885 fix condition ([e2dd0a8](https://github.com/informatievlaanderen/association-registry/commit/e2dd0a8a5fc8bd389d455b2c7f92ae93ddf63e5a))

# [7.24.0](https://github.com/informatievlaanderen/association-registry/compare/v7.23.0...v7.24.0) (2023-09-12)


### Features

* or-1888 handle ContactgegevenVolgensKBOWerdGewijzigd in beheer historiek ([c282500](https://github.com/informatievlaanderen/association-registry/commit/c282500c7ff9df69b9ed87fc0b5294fc4ab8fad8))
* or-1888 place endpoint in correct swagger gorup ([34b3fa0](https://github.com/informatievlaanderen/association-registry/commit/34b3fa096ef572a8bc4c4f3c486a6a59c9fee9e6))
* or-1888 process feedback ([2d556bf](https://github.com/informatievlaanderen/association-registry/commit/2d556bf63d619fd30011c9e1d1e4596efde62777))
* or-1888 rename ContactgegevenVolgensKboWerdGewijzigd naar ContactgegevenUitKboWerdGewijzigd ([c54e08e](https://github.com/informatievlaanderen/association-registry/commit/c54e08ee2bf2adbf0528da3707080d7032a9a04b))
* or-1888 verrijk contactgegevens van KBO ([07b2b3a](https://github.com/informatievlaanderen/association-registry/commit/07b2b3a95ee19d2370420dde8cf1c559fa2de41b))

# [7.23.0](https://github.com/informatievlaanderen/association-registry/compare/v7.22.0...v7.23.0) (2023-09-12)


### Features

* or-1885 test feedback ([f10b014](https://github.com/informatievlaanderen/association-registry/commit/f10b014b4c2ea688a46a2b4d43699e98aead3b30))

# [7.22.0](https://github.com/informatievlaanderen/association-registry/compare/v7.21.1...v7.22.0) (2023-09-12)


### Features

* or-1826 add error messages ([c59ce70](https://github.com/informatievlaanderen/association-registry/commit/c59ce70e83b5730582fc88486117159702a0f2d8))

## [7.21.1](https://github.com/informatievlaanderen/association-registry/compare/v7.21.0...v7.21.1) (2023-09-12)


### Bug Fixes

* or-1885 zetel without capital ([9456566](https://github.com/informatievlaanderen/association-registry/commit/94565660e71fccd4e39993d25c32ca2cc0f1ef87))

# [7.21.0](https://github.com/informatievlaanderen/association-registry/compare/v7.20.1...v7.21.0) (2023-09-12)


### Bug Fixes

* or-1885 historiek message ([de18e6a](https://github.com/informatievlaanderen/association-registry/commit/de18e6a5223b0233363f157b133760e16c2840df))


### Features

* or-1885 Patch endpoint maatschappelijkeZetel ([d05e52e](https://github.com/informatievlaanderen/association-registry/commit/d05e52e39c55ccd17d84db40379ad07a9f73c269))
* or-1885 projecties ([f2eff22](https://github.com/informatievlaanderen/association-registry/commit/f2eff225aca9ac83b09ab00c27f6c0bbf160b7fc))
* or-1885 update documentatie ([9756307](https://github.com/informatievlaanderen/association-registry/commit/9756307a903cb5bf01d84465de137b11244cf16b))

## [7.20.1](https://github.com/informatievlaanderen/association-registry/compare/v7.20.0...v7.20.1) (2023-09-11)


### Bug Fixes

* or-1425 hide stopped verenigingen in publiek detail ([08caaba](https://github.com/informatievlaanderen/association-registry/commit/08caaba8137a1718deca0b7b7d15106fe46ef4d4))

# [7.20.0](https://github.com/informatievlaanderen/association-registry/compare/v7.19.0...v7.20.0) (2023-09-11)


### Features

* or-1826 allow verrijken vertegenwoordigers ([8d121c1](https://github.com/informatievlaanderen/association-registry/commit/8d121c15dbb5891576fc29ab3df8cea93906521e))

# [7.19.0](https://github.com/informatievlaanderen/association-registry/compare/v7.18.0...v7.19.0) (2023-09-11)


### Bug Fixes

* or-1425 make Startdatum nullable Datum in RegistreerFeitelijkeVerenigingCommand ([f4e4685](https://github.com/informatievlaanderen/association-registry/commit/f4e4685dab436e14e20241a461c58404c242e9aa))
* or-1425 rollback removal of vereniging gestopt and add filter ([281bd8b](https://github.com/informatievlaanderen/association-registry/commit/281bd8b93dad8cdf19200c9f01cb573b278e9bef))


### Features

* or-1425 fix musts ([248ce12](https://github.com/informatievlaanderen/association-registry/commit/248ce12d773ad2fedad556417c531179855b80f7))

# [7.18.0](https://github.com/informatievlaanderen/association-registry/compare/v7.17.0...v7.18.0) (2023-09-11)


### Features

* or-1891 project ACM ([0a2a4cc](https://github.com/informatievlaanderen/association-registry/commit/0a2a4cca1d31421af3c720d96009ff99dea37baa))
* or-1891 project beheer deatil ([f63f242](https://github.com/informatievlaanderen/association-registry/commit/f63f2424e20195486e4b9c79c3b54fd9141e2954))
* or-1891 project beheer historiek ([0d632b6](https://github.com/informatievlaanderen/association-registry/commit/0d632b6f432cc5a022646bd3550c608033329007))

# [7.17.0](https://github.com/informatievlaanderen/association-registry/compare/v7.16.0...v7.17.0) (2023-09-08)


### Features

* OR-1981 Use json string for vertegenwoordigers ([936434f](https://github.com/informatievlaanderen/association-registry/commit/936434f8d1b1e4c1ea64dd8ad918fd3e1ecb44f0))

# [7.16.0](https://github.com/informatievlaanderen/association-registry/compare/v7.15.0...v7.16.0) (2023-09-08)


### Features

* or-1891 Bind configuration ([cb93a25](https://github.com/informatievlaanderen/association-registry/commit/cb93a2552da90c9f7e5bd50cfc79250b18ab5f59))

# [7.15.0](https://github.com/informatievlaanderen/association-registry/compare/v7.14.0...v7.15.0) (2023-09-08)


### Features

* or-1891 add logging of value ([2b78a0c](https://github.com/informatievlaanderen/association-registry/commit/2b78a0c10b5c46731bbae13eb580ecdbfea45928))

# [7.14.0](https://github.com/informatievlaanderen/association-registry/compare/v7.13.0...v7.14.0) (2023-09-08)


### Features

* OR-1891 Temp log section ([faba8d0](https://github.com/informatievlaanderen/association-registry/commit/faba8d0a16ddf8b61a6601e85fba71d098c3e937))

# [7.13.0](https://github.com/informatievlaanderen/association-registry/compare/v7.12.1...v7.13.0) (2023-09-08)


### Features

* OR-1425 ensure temp vertegenwoordigers not null ([237b810](https://github.com/informatievlaanderen/association-registry/commit/237b810ef587d0d928d5eaf9af33a25e86e8df0b))
* OR-1425 improve error messages ([f327788](https://github.com/informatievlaanderen/association-registry/commit/f327788073c1f3e5a9541378839efdba6435e29a))
* OR-1891 Add vertegenwoordigers from static source on registration from kbo ([c4664c0](https://github.com/informatievlaanderen/association-registry/commit/c4664c048ac977b6490d04546664ecee84156a05))

## [7.12.1](https://github.com/informatievlaanderen/association-registry/compare/v7.12.0...v7.12.1) (2023-09-07)


### Bug Fixes

* or-1892 fix time in example ([801b803](https://github.com/informatievlaanderen/association-registry/commit/801b80365bb63e3edf7f9992318a2ed1a74d66ab))

# [7.12.0](https://github.com/informatievlaanderen/association-registry/compare/v7.11.1...v7.12.0) (2023-09-07)


### Bug Fixes

* or-1425 small fixes, formattings, and improvements ([dbc63fd](https://github.com/informatievlaanderen/association-registry/commit/dbc63fd8e6f2352095f32fd6de7b4cdde69a83ef))


### Features

* or-1425 stop vereniging missing tests ([3a51c8f](https://github.com/informatievlaanderen/association-registry/commit/3a51c8fd10bc65a1b8542a88497a7c577c14ac26))
* or-1425 stop verenigingen ([dd89c6e](https://github.com/informatievlaanderen/association-registry/commit/dd89c6e7ae75db08127504b7d7d320b1fb05447f))

## [7.11.1](https://github.com/informatievlaanderen/association-registry/compare/v7.11.0...v7.11.1) (2023-09-04)


### Bug Fixes

* or-1892 add all missing attributes in response and request examples of Beheer API ([f17f9c7](https://github.com/informatievlaanderen/association-registry/commit/f17f9c7403975d76537e51722914f10001cacb9c))

# [7.11.0](https://github.com/informatievlaanderen/association-registry/compare/v7.10.0...v7.11.0) (2023-09-04)


### Features

* or-1898 rename Swagger groupnames ([3d48e2a](https://github.com/informatievlaanderen/association-registry/commit/3d48e2a58064a517628f3d3cbabc2af0c98a586b))

# [7.10.0](https://github.com/informatievlaanderen/association-registry/compare/v7.9.0...v7.10.0) (2023-09-04)


### Bug Fixes

* OR-1899 register verenigingdocument in acm ([d891638](https://github.com/informatievlaanderen/association-registry/commit/d891638d7575bf4609172e7b6def74dca222ff4a))


### Features

* or-1865 add status to beheer zoek ([37295b5](https://github.com/informatievlaanderen/association-registry/commit/37295b594b2e1d387cf0581e9aaffb0fb1054036))

# [7.9.0](https://github.com/informatievlaanderen/association-registry/compare/v7.8.1...v7.9.0) (2023-09-04)


### Features

* or-1865 add einddatum to beheer detail ([72e83c6](https://github.com/informatievlaanderen/association-registry/commit/72e83c6ab257ec098895bc89e9409881b130cef4))
* or-1865 add tests ([9187453](https://github.com/informatievlaanderen/association-registry/commit/918745310aa8e09b3a075b2531e41ae883d66036))
* or-1865 update examples ([dcbb176](https://github.com/informatievlaanderen/association-registry/commit/dcbb176f95c33e511fb4af31c208a6f58e201aa5))

## [7.8.1](https://github.com/informatievlaanderen/association-registry/compare/v7.8.0...v7.8.1) (2023-09-01)


### Bug Fixes

* OR-1899 register historiek document ([1d88259](https://github.com/informatievlaanderen/association-registry/commit/1d882594c4683d04cb7e02268d1abfc08ad5c2a7))

# [7.8.0](https://github.com/informatievlaanderen/association-registry/compare/v7.7.1...v7.8.0) (2023-09-01)


### Features

* OR-1899 use auto loading instead of static ([997cd8d](https://github.com/informatievlaanderen/association-registry/commit/997cd8de2636a514a961f210bd282cfc63b181aa))
* update critter stack ([ce45eca](https://github.com/informatievlaanderen/association-registry/commit/ce45eca4e4885561deb65c43e5b5e868c3b31f0d))


### Reverts

* Revert "Revert "feat: marten artifact optimization"" ([daad944](https://github.com/informatievlaanderen/association-registry/commit/daad944c320df9c121b09813d7f82cad38ead09c))
* Revert "Revert "feat: wolverine artifact optimization"" ([aa1e563](https://github.com/informatievlaanderen/association-registry/commit/aa1e563abd3242aa1e24749687b6ddc00c657ed9))

## [7.7.1](https://github.com/informatievlaanderen/association-registry/compare/v7.7.0...v7.7.1) (2023-09-01)


### Bug Fixes

* or-1823 add default value null to roepnaam in public search ([e5d0262](https://github.com/informatievlaanderen/association-registry/commit/e5d0262e1976b919fbb86269e7961c24adfedc6c))

# [7.7.0](https://github.com/informatievlaanderen/association-registry/compare/v7.6.1...v7.7.0) (2023-08-31)


### Features

* update locatieType in beheer detail ([80db829](https://github.com/informatievlaanderen/association-registry/commit/80db829bd4e9c86d7d4c6406e7a9746d77f8b1da))

## [7.6.1](https://github.com/informatievlaanderen/association-registry/compare/v7.6.0...v7.6.1) (2023-08-31)


### Reverts

* Revert "feat: wolverine artifact optimization" ([86cf415](https://github.com/informatievlaanderen/association-registry/commit/86cf415afca570878819ab9576bb10c484144461))
* Revert "feat: marten artifact optimization" ([aaecd08](https://github.com/informatievlaanderen/association-registry/commit/aaecd08ff1f56a0a21fc5ea9e5a4050be3300ac1))

# [7.6.0](https://github.com/informatievlaanderen/association-registry/compare/v7.5.1...v7.6.0) (2023-08-31)


### Bug Fixes

* or-1846 add documentation to roepnaam in swagger docs ([6e2527f](https://github.com/informatievlaanderen/association-registry/commit/6e2527f1049fb1c43bf4463ab92f84dcefb0a16b))
* or-1846 add INSZ to examples ([d7b9a66](https://github.com/informatievlaanderen/association-registry/commit/d7b9a666170ab9267a906a110801f8c6397e4efa))
* or-1846 fix update method in projecties ([0e8989a](https://github.com/informatievlaanderen/association-registry/commit/0e8989a4a642a69ae8db2844841437670010ad38))


### Features

* marten artifact optimization ([d30962a](https://github.com/informatievlaanderen/association-registry/commit/d30962a24a8f82363a9da543135225af47c1c9ff))
* wolverine artifact optimization ([6db1f1b](https://github.com/informatievlaanderen/association-registry/commit/6db1f1b84228734fbe23df1bccdd6095d584116d))

## [7.5.1](https://github.com/informatievlaanderen/association-registry/compare/v7.5.0...v7.5.1) (2023-08-31)


### Bug Fixes

* small improvements to docs ([9baba4e](https://github.com/informatievlaanderen/association-registry/commit/9baba4e93a036abf8329e77faa88f32861d9e220))

# [7.5.0](https://github.com/informatievlaanderen/association-registry/compare/v7.4.1...v7.5.0) (2023-08-31)


### Features

* or-1889 add tests ([5da9fbb](https://github.com/informatievlaanderen/association-registry/commit/5da9fbba100387ef9d5b5147ad2424c254dc43b4))
* or-1889 return 404 if publiek context is not found ([3b797da](https://github.com/informatievlaanderen/association-registry/commit/3b797daf476b9a031a58712a46cdad5ae8daee4f))

## [7.4.1](https://github.com/informatievlaanderen/association-registry/compare/v7.4.0...v7.4.1) (2023-08-31)


### Bug Fixes

* OR-1823 multiple improvements in swagger docs ([764d688](https://github.com/informatievlaanderen/association-registry/commit/764d6880d8ef4c6b60221da7969434c981bf1c37))

# [7.4.0](https://github.com/informatievlaanderen/association-registry/compare/v7.3.1...v7.4.0) (2023-08-31)


### Bug Fixes

* or-1846 add insz to the BeheerVerenigingDetailMapper ([a9f66ac](https://github.com/informatievlaanderen/association-registry/commit/a9f66ac3ef4ba783722a9c7f852044c990bba142))


### Features

* or-1846 add insz to vertegenwoordiger in beheer detail ([541494f](https://github.com/informatievlaanderen/association-registry/commit/541494f8782997af7ed90a579fda26de99627d87))

## [7.3.1](https://github.com/informatievlaanderen/association-registry/compare/v7.3.0...v7.3.1) (2023-08-29)


### Bug Fixes

* or-1889 return 404 on gets if not found, return 400 on anything else if not found ([f3aee6a](https://github.com/informatievlaanderen/association-registry/commit/f3aee6a3236efa17a3003cfb762243e895c4b25f))

# [7.3.0](https://github.com/informatievlaanderen/association-registry/compare/v7.2.1...v7.3.0) (2023-08-29)


### Features

* OR-1884 Add 409 to swagger for Afdelingen ([eb08046](https://github.com/informatievlaanderen/association-registry/commit/eb080465cb15fea4f7671eb54ffad84faeacb370))

## [7.2.1](https://github.com/informatievlaanderen/association-registry/compare/v7.2.0...v7.2.1) (2023-08-29)


### Bug Fixes

* or-1890 store all events in one go with the correct version ([2c959b8](https://github.com/informatievlaanderen/association-registry/commit/2c959b821369ce5084a848d10150bb93de312eae))

# [7.2.0](https://github.com/informatievlaanderen/association-registry/compare/v7.1.0...v7.2.0) (2023-08-28)


### Features

* or-1880 add doelgroep to basisgegevens from verenigingMetRechtspersoonlijkheid ([32a3263](https://github.com/informatievlaanderen/association-registry/commit/32a32633c512b2071b06a48ea9f712bdf7575e49))
* OR-1880 allow request if it only contains doelgroep ([c522cd5](https://github.com/informatievlaanderen/association-registry/commit/c522cd5906705931c8cacd6de919bac3fc3be1aa))

# [7.1.0](https://github.com/informatievlaanderen/association-registry/compare/v7.0.0...v7.1.0) (2023-08-28)


### Bug Fixes

* OR-1823 map sleutels in ES ([b1ce029](https://github.com/informatievlaanderen/association-registry/commit/b1ce029642b31db54d4cd7e735e4900a98476343))


### Features

* OR-1823 Add roepnaam to examples ([51cf326](https://github.com/informatievlaanderen/association-registry/commit/51cf326b151d5515508b6ab63de4462a636b1790))
* or-1823 add roepnaam to wijzigbasisgegevens ([512c486](https://github.com/informatievlaanderen/association-registry/commit/512c486c05a3f5fe9789750d3af525daccbb9d6b))
* OR-1823 Add roepnaam to WijzigBasisgegevensValidator ([546f2f8](https://github.com/informatievlaanderen/association-registry/commit/546f2f8d33bfa99f52989ba7dbbe5777b31f0784))
* OR-1823 Allow logging elasticsearch responses ([ab5e5c7](https://github.com/informatievlaanderen/association-registry/commit/ab5e5c7bdf8f27ad66a635ff786b5aea2bf891a9))
* or-1823 project to historiek and detail ([f05d595](https://github.com/informatievlaanderen/association-registry/commit/f05d5955e42ccc245140ce95e5f2cfb8f3b3872c))
* or-1823 roepnaam in publieke projecties ([27608cb](https://github.com/informatievlaanderen/association-registry/commit/27608cb51006dbf54defc58c4c636bf9f3641eed))

# [7.0.0](https://github.com/informatievlaanderen/association-registry/compare/v6.21.1...v7.0.0) (2023-08-24)


### Features

* OR-1878 move endpoint for patching kbo verenigingen ([40b2a8a](https://github.com/informatievlaanderen/association-registry/commit/40b2a8a03c29c07b37bed42d7a242ddf018919e9))


### BREAKING CHANGES

* uri change from /v1/verenigingen/kbo/{vCode} to
/v1/verenigingen/{vCode}/kbo

## [6.21.1](https://github.com/informatievlaanderen/association-registry/compare/v6.21.0...v6.21.1) (2023-08-24)


### Bug Fixes

* or-1825 add mogelijke waarden voor bron in documentatie ([0a77c76](https://github.com/informatievlaanderen/association-registry/commit/0a77c7653672e05e28ae95e0df7cb404ce2ce66f))

# [6.21.0](https://github.com/informatievlaanderen/association-registry/compare/v6.20.1...v6.21.0) (2023-08-24)


### Features

* or-1824 change error messages ([ba56fef](https://github.com/informatievlaanderen/association-registry/commit/ba56fef356c9cb543fe736f117bbb5f1781de413))

## [6.20.1](https://github.com/informatievlaanderen/association-registry/compare/v6.20.0...v6.20.1) (2023-08-24)


### Bug Fixes

* or-1825 change errormessages ([1010035](https://github.com/informatievlaanderen/association-registry/commit/10100357bc413f0a6421ed7d83744ff0ded789fe))

# [6.20.0](https://github.com/informatievlaanderen/association-registry/compare/v6.19.0...v6.20.0) (2023-08-24)


### Features

* or-1877 add examples with bron ([85369f3](https://github.com/informatievlaanderen/association-registry/commit/85369f3f1b5f9206e0586402cf205a49bd5a3e34))

# [6.19.0](https://github.com/informatievlaanderen/association-registry/compare/v6.18.1...v6.19.0) (2023-08-24)


### Features

* or-1824 add contactgegeven to vereniging met rechtspersoonlijkheid ([23cf5c6](https://github.com/informatievlaanderen/association-registry/commit/23cf5c6d4d453fd7ec798497bfba831007a53eb9))
* or-1824 remove contactgegeven from vereniging met rechtspersoonljkheid ([fcf0148](https://github.com/informatievlaanderen/association-registry/commit/fcf01485f900869464b9da2ad9e426c0e508f3fd))
* or-1824 update contactgegevens for vereniging met rechtspersoonlijkheid ([b17762d](https://github.com/informatievlaanderen/association-registry/commit/b17762d9312d81098390d9f2163bf6a7eff19fc5))

## [6.18.1](https://github.com/informatievlaanderen/association-registry/compare/v6.18.0...v6.18.1) (2023-08-23)


### Bug Fixes

* or-1873 optimise formatting of text in beheer historiek swagger ([9f7cc40](https://github.com/informatievlaanderen/association-registry/commit/9f7cc402863eaaad44daddc8d4dac04ee06a6ee8))
* or-1877 prevent override of bron in contactgegevens ([289b31e](https://github.com/informatievlaanderen/association-registry/commit/289b31e0ea3bbd63b3b5cc2f80d4f98e49687e99))

# [6.18.0](https://github.com/informatievlaanderen/association-registry/compare/v6.17.1...v6.18.0) (2023-08-23)


### Features

* or-1825 Allow kbo verenigingen to add non-kbo locations ([d0f184b](https://github.com/informatievlaanderen/association-registry/commit/d0f184b2c85d2471cd7146d5d3086c5467e2557a))
* or-1825 prevent MaatschappelijkeZetel from beÃing added ([ef70757](https://github.com/informatievlaanderen/association-registry/commit/ef7075707da5f0e13bbc33fbaf0876c324f9fbea))
* or-1825 verwijder locaties van KBO vereniging ([87da011](https://github.com/informatievlaanderen/association-registry/commit/87da01153ea266bed8646f5bcb3071ff99ffabed))
* or-1825 wijzig locaties op kbo verenigingen ([5734615](https://github.com/informatievlaanderen/association-registry/commit/5734615732e449a27033dc6f999c9172668600c3))

## [6.17.1](https://github.com/informatievlaanderen/association-registry/compare/v6.17.0...v6.17.1) (2023-08-22)


### Bug Fixes

* or-1873 add extra info to beheer historiek swagger documentation ([4597eae](https://github.com/informatievlaanderen/association-registry/commit/4597eaee4b1233a19cda6a72b0c1d32af6a16f5f))

# [6.17.0](https://github.com/informatievlaanderen/association-registry/compare/v6.16.2...v6.17.0) (2023-08-22)


### Bug Fixes

* or-1877 use Bron.Waarde in Json strings ([1a53802](https://github.com/informatievlaanderen/association-registry/commit/1a53802665033073720fbc3d401f5fa2903c9d59))


### Features

* or-1877 add Bron Enum ([5a0a5d3](https://github.com/informatievlaanderen/association-registry/commit/5a0a5d376c9eb4bd29fe976ad6031f5bcc92e434))
* or-1877 add bron to beheer detail ([482c8cf](https://github.com/informatievlaanderen/association-registry/commit/482c8cf68e03f2e03418854e8bdba579726fb9aa))
* or-1877 remove beheerBasisUrl from metadata ([5babb07](https://github.com/informatievlaanderen/association-registry/commit/5babb0737cf45b03f522a5230ba29e3e0969b3a2))

## [6.16.2](https://github.com/informatievlaanderen/association-registry/compare/v6.16.1...v6.16.2) (2023-08-18)


### Bug Fixes

* or-1864 fix bugs ([b06e6cc](https://github.com/informatievlaanderen/association-registry/commit/b06e6cce79e730963d297732579a66cdace48dc1))

## [6.16.1](https://github.com/informatievlaanderen/association-registry/compare/v6.16.0...v6.16.1) (2023-08-18)


### Bug Fixes

* or-1864 ask marten for sequence for expected sequence ([0cc349f](https://github.com/informatievlaanderen/association-registry/commit/0cc349f1160894874cb043cecaba9fae272e3b96))

# [6.16.0](https://github.com/informatievlaanderen/association-registry/compare/v6.15.0...v6.16.0) (2023-08-17)


### Features

* OR-1856 create resx for exception messages ([b262268](https://github.com/informatievlaanderen/association-registry/commit/b262268f2ab1969c84e09cb7f931a537c9324413))

# [6.15.0](https://github.com/informatievlaanderen/association-registry/compare/v6.14.0...v6.15.0) (2023-08-17)


### Features

* or-1864 maatschappelijke zetel niet overgenomen uti kbo ([9052ec0](https://github.com/informatievlaanderen/association-registry/commit/9052ec093f2e089f754947f0c9025d3e64ebed90))

# [6.14.0](https://github.com/informatievlaanderen/association-registry/compare/v6.13.0...v6.14.0) (2023-08-17)


### Features

* or-1863 add GSM to cases ([8f4b86e](https://github.com/informatievlaanderen/association-registry/commit/8f4b86e4184f36e321f5eabd6bf820ffc67cab0e))
* or-1863 revert changes to detail projecties ([469c8ec](https://github.com/informatievlaanderen/association-registry/commit/469c8ecdf9b3315be81b0c97e16ca89f806d6872))
* or-1863 when contactgegeven is not valid ([61c99c3](https://github.com/informatievlaanderen/association-registry/commit/61c99c39856882e16f392036e32afcf3878cd49d))

# [6.13.0](https://github.com/informatievlaanderen/association-registry/compare/v6.12.0...v6.13.0) (2023-08-17)


### Features

* or-1861 add GSM from magdaKbo ([adc547f](https://github.com/informatievlaanderen/association-registry/commit/adc547fab97f4b9d62bbaa0b5fd03222527f251b))
* or-1861 commit events with initiator ([16f55c8](https://github.com/informatievlaanderen/association-registry/commit/16f55c888825a3397e35aaf375c232991bbdeb53))

# [6.12.0](https://github.com/informatievlaanderen/association-registry/compare/v6.11.1...v6.12.0) (2023-08-16)


### Features

* or-1861 return contactgegevens from kbo in admin historiek and admin detail ([2b79f49](https://github.com/informatievlaanderen/association-registry/commit/2b79f4983a9e56100b4b5271dd25842769ad21a6))
* or-1861 return contactgegevens in publiek detail ([61047be](https://github.com/informatievlaanderen/association-registry/commit/61047be45333e25f237e7bba122b7c71df1fe58f))

## [6.11.1](https://github.com/informatievlaanderen/association-registry/compare/v6.11.0...v6.11.1) (2023-08-14)


### Bug Fixes

* or-1850 fix swagger doc errors ([e736024](https://github.com/informatievlaanderen/association-registry/commit/e7360247689ae2f71322b830a91ba0149dc73d0d))

# [6.11.0](https://github.com/informatievlaanderen/association-registry/compare/v6.10.2...v6.11.0) (2023-08-11)


### Bug Fixes

* or-1862 use Verenigingstype i.p.v. Rechtsvorm ([3afa17c](https://github.com/informatievlaanderen/association-registry/commit/3afa17c8dcd561b9354dd699f5d27eb46040e293))


### Features

* or-1862 add event in admin projections ([5592a7c](https://github.com/informatievlaanderen/association-registry/commit/5592a7cb2495d645cf3e260ee12ed03012a97ecb))
* or-1862 add event to public projections ([a9c3758](https://github.com/informatievlaanderen/association-registry/commit/a9c3758d3cd1de514e35e55824cb514b6259fd8e))
* or-1862 add maatschappelijke zetel to eventstream ([41a2f4f](https://github.com/informatievlaanderen/association-registry/commit/41a2f4fc5bea2aa84162d5b1831e1dfc92a43c18))
* or-1862 rework VerenigingsType and Rechtsvorm to better compatible with each other ([acfb87d](https://github.com/informatievlaanderen/association-registry/commit/acfb87dc6d41a993d6185c8485aa87a8eca7046b))

## [6.10.2](https://github.com/informatievlaanderen/association-registry/compare/v6.10.1...v6.10.2) (2023-08-11)


### Bug Fixes

* or-1848 correct e-mail in messages ([0958a06](https://github.com/informatievlaanderen/association-registry/commit/0958a0682f29b7d26476d15313701258075f9994))
* or-1848 correct e-mail property in beheer historiek for all events ([d2db202](https://github.com/informatievlaanderen/association-registry/commit/d2db202f5f08c33912bcf774f006a9b824d1a34e))

## [6.10.1](https://github.com/informatievlaanderen/association-registry/compare/v6.10.0...v6.10.1) (2023-08-11)


### Bug Fixes

* or-1820 update the error description ([4c6b6ae](https://github.com/informatievlaanderen/association-registry/commit/4c6b6ae94d110edcc292328cb9f6db7f1456736a))

# [6.10.0](https://github.com/informatievlaanderen/association-registry/compare/v6.9.2...v6.10.0) (2023-08-10)


### Bug Fixes

* or-1860 resolve issues ([dce3f35](https://github.com/informatievlaanderen/association-registry/commit/dce3f3532e08d1e6dfa480436e2a2d21ebbe4e46))
* or-1860 update wiremock xml to match response from server ([d08127d](https://github.com/informatievlaanderen/association-registry/commit/d08127de7b2dc88b0da540d878c1119f6a5dfd25))


### Features

* or-1860 add basisgegevens from Kbo ([e640e45](https://github.com/informatievlaanderen/association-registry/commit/e640e45ed0945a88baba345b5c6d8a7cbaad042d))
* or-1860 fetch naam in volgorde volgens taalcodes nl, fr, du, en ([70731b4](https://github.com/informatievlaanderen/association-registry/commit/70731b42c9ec1b38879d80492fb05acbd6584c31))
* or-1860 use naam if only one found, otherwise find best fit by taalcode ([a48a46b](https://github.com/informatievlaanderen/association-registry/commit/a48a46be516507a43ff737110527fc94163b7c59))

## [6.9.2](https://github.com/informatievlaanderen/association-registry/compare/v6.9.1...v6.9.2) (2023-08-08)


### Bug Fixes

* or-1848 fix grammar in e-mail ([7ba5d91](https://github.com/informatievlaanderen/association-registry/commit/7ba5d91a8ce38f7dbf5058a6fba337fcd64d87fe))

## [6.9.1](https://github.com/informatievlaanderen/association-registry/compare/v6.9.0...v6.9.1) (2023-08-08)


### Bug Fixes

* OR-1820 handle unknown kbo nrs and vestigingen ([dfcba08](https://github.com/informatievlaanderen/association-registry/commit/dfcba083bc3058173d40e83d02b4a809ebd7228f))
* or-1849 add missing space ([7495e6d](https://github.com/informatievlaanderen/association-registry/commit/7495e6d1091c4a2d3e630632cae71734a97cb026))

# [6.9.0](https://github.com/informatievlaanderen/association-registry/compare/v6.8.1...v6.9.0) (2023-08-04)


### Bug Fixes

* or-1852 add waarde to test ([3f7775e](https://github.com/informatievlaanderen/association-registry/commit/3f7775edc2df6c0883cc3e0e184b0b0eb0a74c31))


### Features

* or-1852 add test for bugfix ([2696d65](https://github.com/informatievlaanderen/association-registry/commit/2696d6571dbf6e5aa0704b9e7e9784c3226b71c2))
* or-1852 apply LocatieWerdGewijzigd ([f850172](https://github.com/informatievlaanderen/association-registry/commit/f850172cbae48bf67176a00076b88f5e1ff19d47))

## [6.8.1](https://github.com/informatievlaanderen/association-registry/compare/v6.8.0...v6.8.1) (2023-08-03)

# [6.8.0](https://github.com/informatievlaanderen/association-registry/compare/v6.7.0...v6.8.0) (2023-08-03)


### Features

* or-1820 add afzender, hoedaingheid en ontvanger to liveMagdaOptions ([0a57700](https://github.com/informatievlaanderen/association-registry/commit/0a577008f8c3ef27808f6c159a71b45a611138a2))
* or-1820 add integratie testen die niet herhaalbaar zijn op postman ([94b2dcf](https://github.com/informatievlaanderen/association-registry/commit/94b2dcffce0583d2c29c0251e287c776ab271f56))

# [6.7.0](https://github.com/informatievlaanderen/association-registry/compare/v6.6.0...v6.7.0) (2023-08-01)


### Features

* or-1820 handle the fact that magda does not provide ns on header and body ([e98acf0](https://github.com/informatievlaanderen/association-registry/commit/e98acf0d113ed21796076102033026e11429245c))
* or-1820 rebase onto or-1833 ([f9caa18](https://github.com/informatievlaanderen/association-registry/commit/f9caa181bf33db1faf5e37a0ad1c6649aa9ea396))
* or-1820 use correct name ([b76204c](https://github.com/informatievlaanderen/association-registry/commit/b76204ce0d6678c56ec6ab525876f7857a7ec990))
* or-1820 validate rechtsvorm from Kbo ([0585728](https://github.com/informatievlaanderen/association-registry/commit/05857285e063dbfea523521fd7103643a71e748c))
* or-1820 Validate registratie via Magda Kbo ([9a13bfa](https://github.com/informatievlaanderen/association-registry/commit/9a13bfafbf71217f564af2b1318d07f2348c4e02))
* or-1833 integrate magda to verify existance of kbonumber ([4e13825](https://github.com/informatievlaanderen/association-registry/commit/4e138258a8e1aa7184b0f4392410218ab6cac623))
* or-1833 integrate magda to verify existance of kbonumber ([b15eb81](https://github.com/informatievlaanderen/association-registry/commit/b15eb8107d3ca17fd94a884b0177a72f89733adc))
* or-1833 integrate magda to verify existance of kbonumber ([a439b1a](https://github.com/informatievlaanderen/association-registry/commit/a439b1ab18c5a2d500e40a16ed6fe168752a982a))

# [6.6.0](https://github.com/informatievlaanderen/association-registry/compare/v6.5.0...v6.6.0) (2023-07-10)


### Features

* or-1813 make capitalization uniform among request headers ([d205b2c](https://github.com/informatievlaanderen/association-registry/commit/d205b2cfa5f93452babf8ca34c8a53a4253d1b84))

# [6.5.0](https://github.com/informatievlaanderen/association-registry/compare/v6.4.1...v6.5.0) (2023-07-07)


### Features

* or-1813 update swagger docs ([6c3a92b](https://github.com/informatievlaanderen/association-registry/commit/6c3a92ba9d5fe242b3882f88a500f6e36f5bbd37))

## [6.4.1](https://github.com/informatievlaanderen/association-registry/compare/v6.4.0...v6.4.1) (2023-07-06)


### Bug Fixes

* or-1763 fix ignoring the doelgroep when it is not provided for a wijzig basisgegevens ([f65c1d9](https://github.com/informatievlaanderen/association-registry/commit/f65c1d9e0d9853f78fd4254b1a02af6a92e6e1e8))

# [6.4.0](https://github.com/informatievlaanderen/association-registry/compare/v6.3.0...v6.4.0) (2023-07-06)


### Bug Fixes

* or-1813 add missing possible 200 status code to edit endopints ([8e1d41b](https://github.com/informatievlaanderen/association-registry/commit/8e1d41ba7e70d2cd6d972c9a09ae76621a8cda4e))
* or-1813 correct documentation on the VR-sequence in edit endpoints ([a4b6ca2](https://github.com/informatievlaanderen/association-registry/commit/a4b6ca2ea3768d2de8abac782518d92aed7ee3c1))
* or-1813 correct the summary of wijzig basisgegevens for vereniging met rechtspersoonlijkheid ([1a9b3f0](https://github.com/informatievlaanderen/association-registry/commit/1a9b3f0636f20f2fd39793f03041490123ca716b))


### Features

* or-1763 allow wijzig doelgroep as part of the wijzig basisgegevens endpoint ([5523f51](https://github.com/informatievlaanderen/association-registry/commit/5523f51eccc2254b97a099f98aa69c44316a7fef))

# [6.3.0](https://github.com/informatievlaanderen/association-registry/compare/v6.2.1...v6.3.0) (2023-07-06)


### Features

* or-1763 allow doelgroep when registreer vereniging ([963ebeb](https://github.com/informatievlaanderen/association-registry/commit/963ebeb5beb0362816c00757b4c2062784c9635b))

## [6.2.1](https://github.com/informatievlaanderen/association-registry/compare/v6.2.0...v6.2.1) (2023-07-06)


### Bug Fixes

* or-1772 add json-ld context to historiek response examples ([a240f7c](https://github.com/informatievlaanderen/association-registry/commit/a240f7c16da79e9c3cfb8af3b99ed6c1d90db916))

# [6.2.0](https://github.com/informatievlaanderen/association-registry/compare/v6.1.1...v6.2.0) (2023-07-06)


### Features

* or-1772 add json-ld context for beheer historiek ([f8c1756](https://github.com/informatievlaanderen/association-registry/commit/f8c1756b9656f170ea249c973ce26bb99bb1aa59))
* or-1815 add contexten route to the swagger documentation for beheer and publieke API ([e4cf721](https://github.com/informatievlaanderen/association-registry/commit/e4cf721198465129877d76244b0c757b2b23b82e))

## [6.1.1](https://github.com/informatievlaanderen/association-registry/compare/v6.1.0...v6.1.1) (2023-07-06)


### Bug Fixes

* or-1779 correct swagger documentation and return 200 when no changes were detected ([9134ed8](https://github.com/informatievlaanderen/association-registry/commit/9134ed8c1707fe9d16b726f28ec9b1222daac2d3))
* OR-1779 fix typo ([62f87e1](https://github.com/informatievlaanderen/association-registry/commit/62f87e19301f84bcee96b5c6366be07cb881ea5b))

# [6.1.0](https://github.com/informatievlaanderen/association-registry/compare/v6.0.0...v6.1.0) (2023-07-05)


### Bug Fixes

* or-1779 introduce IsEquivalentTo in locatie for wijzig locatie ([af73787](https://github.com/informatievlaanderen/association-registry/commit/af737877550fabb3d40329160175d168e2f0696c))


### Features

* or-1709 ensure locaties, contactgegevens and vertegenwoordigers are sorted by their Id in all projections ([2311cc1](https://github.com/informatievlaanderen/association-registry/commit/2311cc1f24b9370c68e52ef0c45537ee0f7134f6))
* or-1779 allow wijzig locatie ([621ba50](https://github.com/informatievlaanderen/association-registry/commit/621ba50fecf10664193ae8513f7da126353b6767))

# [6.0.0](https://github.com/informatievlaanderen/association-registry/compare/v5.0.1...v6.0.0) (2023-07-04)


### Features

* OR-1794 remove doelgroep and activiteiten ([8800f00](https://github.com/informatievlaanderen/association-registry/commit/8800f00dc42b6489d72de4db2e056dbb7a39f883))


### BREAKING CHANGES

* doelgroep and activiteiten are removed from the search and potential duplicates results

## [5.0.1](https://github.com/informatievlaanderen/association-registry/compare/v5.0.0...v5.0.1) (2023-07-04)


### Bug Fixes

* OR-1778 add locatieId to publiekDetailProjectie and add locaties to afdelingWerdGeregistreerd event apply ([b13ea4e](https://github.com/informatievlaanderen/association-registry/commit/b13ea4e1658411c96521fc3aa5f5fe00e7eaf778))

# [5.0.0](https://github.com/informatievlaanderen/association-registry/compare/v4.1.0...v5.0.0) (2023-07-03)


### Bug Fixes

* OR-1796 remove duplicate initiator header from swagger documentation ([72aa62c](https://github.com/informatievlaanderen/association-registry/commit/72aa62ca4f1d1930d75d7a5fd830adbe53fa28e5))


### Features

* or-1796 add initiator to all calls ([034863c](https://github.com/informatievlaanderen/association-registry/commit/034863c4e836902f424cbdcaa451549248fac2cb))


### BREAKING CHANGES

* Initiator header is now required on all requests

# [4.1.0](https://github.com/informatievlaanderen/association-registry/compare/v4.0.0...v4.1.0) (2023-07-03)


### Features

* or-1777 fix documentation + add example ([7822c89](https://github.com/informatievlaanderen/association-registry/commit/7822c89babf6a7c7e4f324f5e40fb07b283e661b))
* or-1778 update publiek detail projection ([9423266](https://github.com/informatievlaanderen/association-registry/commit/9423266f06fadfb81472d6956edf868ab3fde4d2))

# [4.0.0](https://github.com/informatievlaanderen/association-registry/compare/v3.32.0...v4.0.0) (2023-07-03)


### Features

* or-1765 add correlationId ([4217c09](https://github.com/informatievlaanderen/association-registry/commit/4217c09b67f42b0efa4da51e8dd9927189d4d7ee))
* or-1765 add correlationId to documentation ([fb57447](https://github.com/informatievlaanderen/association-registry/commit/fb57447dade9c009ee45499927504f27ae9d4125))


### BREAKING CHANGES

* all request now require x-correlation-id header

# [3.32.0](https://github.com/informatievlaanderen/association-registry/compare/v3.31.0...v3.32.0) (2023-06-30)


### Features

* or-1778 allow remove locatie (no projections) ([3f33403](https://github.com/informatievlaanderen/association-registry/commit/3f33403c43801e9dd3d6e89c0ae064ba3cab3ee1))
* or-1778 verwijderLocatie in projections ([492789c](https://github.com/informatievlaanderen/association-registry/commit/492789caeb05eead938d7dcd89a12ad1d57eccc1))

# [3.31.0](https://github.com/informatievlaanderen/association-registry/compare/v3.30.1...v3.31.0) (2023-06-30)


### Features

* OR-1806 add maatschappelijke zetel as locatietype to response models ([916cd25](https://github.com/informatievlaanderen/association-registry/commit/916cd2576f14b256e2b7160dd54a69512f84bac5))

## [3.30.1](https://github.com/informatievlaanderen/association-registry/compare/v3.30.0...v3.30.1) (2023-06-29)


### Bug Fixes

* OR-1777 fix locatieWerdToegevoegd Historiek ([b5bc769](https://github.com/informatievlaanderen/association-registry/commit/b5bc769e1484690aa2628d82edcd1f84befface9))
* or-1777 fix unit test for historiek ([b84921f](https://github.com/informatievlaanderen/association-registry/commit/b84921f26d118de8aa79d9cbc3130b497d7abc69))

# [3.30.0](https://github.com/informatievlaanderen/association-registry/compare/v3.29.1...v3.30.0) (2023-06-27)


### Features

* OR-1777 allow toevoegen locatie ([bc96195](https://github.com/informatievlaanderen/association-registry/commit/bc96195ae0f841df6ad9e96449c8192801ca2cde))

## [3.29.1](https://github.com/informatievlaanderen/association-registry/compare/v3.29.0...v3.29.1) (2023-06-23)


### Bug Fixes

* or-1776 fix null reference exception, replace adres by adresvoorstelling in publiek en beheer zoek ([6fd7cfb](https://github.com/informatievlaanderen/association-registry/commit/6fd7cfbc039e262e57cbccd5f8977abae6af6504))

# [3.29.0](https://github.com/informatievlaanderen/association-registry/compare/v3.28.3...v3.29.0) (2023-06-22)


### Bug Fixes

* or-1776 don't compare adressen and adresIds when they are null; rename adresvoorstelling ([9e7bfc8](https://github.com/informatievlaanderen/association-registry/commit/9e7bfc8239acb7e36d1712e70175fb9894e3c0f4))
* or-1776 fix reference to AdresId ([f870e34](https://github.com/informatievlaanderen/association-registry/commit/f870e343a093a6c7b4a037d18ca61e6c1da80bb2))


### Features

* or-1776 add  adresid to publiek detail ([fdb2662](https://github.com/informatievlaanderen/association-registry/commit/fdb2662f42b01bd3b570bb1d92b68ac111021ced))
* or-1776 add adresId to beheer detail ([a0cfd6f](https://github.com/informatievlaanderen/association-registry/commit/a0cfd6f119d7b30602d038a20ca1144120f4b186))
* or-1776 add AdresId to Locatie and replace Hoofdlocatie by IsPrimair ([dfa40d9](https://github.com/informatievlaanderen/association-registry/commit/dfa40d95f49ee7d8728e61627e398e88ef4e298e))
* or-1776 add AdresId to registreer FV request [WIP ([5cb4dc7](https://github.com/informatievlaanderen/association-registry/commit/5cb4dc7c454405d4589a67b8653e5af709cac53f))
* or-1776 add bron to responses ([7dc5842](https://github.com/informatievlaanderen/association-registry/commit/7dc5842ab8904684253556399610b7acb5dffbfd))
* or-1776 merge branches back together ([42b1de7](https://github.com/informatievlaanderen/association-registry/commit/42b1de7782af432c08074db217e2db5c66506a7d))
* or-1776 merge with projections ([b931ff1](https://github.com/informatievlaanderen/association-registry/commit/b931ff154c01c0655809e097e1350265937e5a97))
* or-1776 setup adres event contract ([407ca8b](https://github.com/informatievlaanderen/association-registry/commit/407ca8b00d5bf08785704246cff6fb82bfbef962))

## [3.28.3](https://github.com/informatievlaanderen/association-registry/compare/v3.28.2...v3.28.3) (2023-06-21)


### Bug Fixes

* or-1775 remove locatieId from publiek detail ([72d09d1](https://github.com/informatievlaanderen/association-registry/commit/72d09d10a2c826ebd14c7e32009b8ceb20d7acbf))

## [3.28.2](https://github.com/informatievlaanderen/association-registry/compare/v3.28.1...v3.28.2) (2023-06-20)


### Bug Fixes

* or-1775 remove locatieId from beheer zoek, publiek zoek en detail projections ([a62175b](https://github.com/informatievlaanderen/association-registry/commit/a62175b2cbed7dc4ba2491e0976c8eb6d9ded423))

## [3.28.1](https://github.com/informatievlaanderen/association-registry/compare/v3.28.0...v3.28.1) (2023-06-20)


### Bug Fixes

* or-1701 apply isUitgeschrevenUitPubliekeDatastroom to verenigingState ([de656f9](https://github.com/informatievlaanderen/association-registry/commit/de656f9bce40f69dd4f237ab25e590924d25bbd6))

# [3.28.0](https://github.com/informatievlaanderen/association-registry/compare/v3.27.0...v3.28.0) (2023-06-19)


### Features

* or-1780 remove InPubliekeStroom for Afdeling ([8b66279](https://github.com/informatievlaanderen/association-registry/commit/8b662798c0971bbd21d62ce2d635d2d40df05f10))

# [3.27.0](https://github.com/informatievlaanderen/association-registry/compare/v3.26.0...v3.27.0) (2023-06-19)


### Features

* or-1775 add locatieId ([ee0b38b](https://github.com/informatievlaanderen/association-registry/commit/ee0b38b7c54f49203ee6284cdeed24c166b388f9))

# [3.26.0](https://github.com/informatievlaanderen/association-registry/compare/v3.25.0...v3.26.0) (2023-06-19)


### Bug Fixes

* or-1717 adjust swagger collections ([6188989](https://github.com/informatievlaanderen/association-registry/commit/6188989edbaa89ce4713a987347ba2020291fc17))


### Features

* or-1717 add validator for pagination query params (admin) ([1431d7b](https://github.com/informatievlaanderen/association-registry/commit/1431d7b358e3b8ef37d9dd98cd08a6f9bc012e57))
* or-1717 add validator for pagination query params (public) ([298dbb0](https://github.com/informatievlaanderen/association-registry/commit/298dbb0a8250c5e36e6726951bf4834933627590))

# [3.25.0](https://github.com/informatievlaanderen/association-registry/compare/v3.24.0...v3.25.0) (2023-06-19)


### Features

* or-1701 apply IsUitgeschrevenUitPubliekeStroom to beheer projecties ([50f941e](https://github.com/informatievlaanderen/association-registry/commit/50f941eafef71ec31581e3527e27cdeaf682fd27))

# [3.24.0](https://github.com/informatievlaanderen/association-registry/compare/v3.23.0...v3.24.0) (2023-06-19)


### Bug Fixes

* or-1747 modify detail link to gerelateerde vereniging to string and empty string when no vCode is known ([9069aaa](https://github.com/informatievlaanderen/association-registry/commit/9069aaa7d2ef5d1ceffe0109b80759077943cc69))


### Features

* or-1701 only show public association in publiek detail ([572842e](https://github.com/informatievlaanderen/association-registry/commit/572842e585099d3b11ca063d8fceddbe0779e933))

# [3.23.0](https://github.com/informatievlaanderen/association-registry/compare/v3.22.0...v3.23.0) (2023-06-16)


### Features

* or-1701 allow patch to be executed with only IsUitgeschrevenUitPubliekeDatastroom ([5cb5d01](https://github.com/informatievlaanderen/association-registry/commit/5cb5d01632dbf098e8a159795fad7e59314aaa62))
* or-1701 project IsUitgeschrevenUitPubliekStroom from registratie events ([5b2ce2d](https://github.com/informatievlaanderen/association-registry/commit/5b2ce2dbb34a65fb97aa8e7c3752c9b86c19a7bb))

# [3.22.0](https://github.com/informatievlaanderen/association-registry/compare/v3.21.1...v3.22.0) (2023-06-16)


### Features

* or-1422 build admin projectionhost ([5b83c89](https://github.com/informatievlaanderen/association-registry/commit/5b83c89e57a8e7482610085c83fb83ec7f8783e4))
* or-1422 fix assembly location ([a1381ca](https://github.com/informatievlaanderen/association-registry/commit/a1381caf6e7200c875b07b5ccb05a17992a0b5f3))
* or-1422 split projectionhost from admin api ([9a48f11](https://github.com/informatievlaanderen/association-registry/commit/9a48f11ef5287868dacdbda0d3941d68580da213))
* or-1422 unify projection hosts; fix wolverine namespace issue ([330e846](https://github.com/informatievlaanderen/association-registry/commit/330e84666612e34c520366feefd1b3207f334849))

## [3.21.1](https://github.com/informatievlaanderen/association-registry/compare/v3.21.0...v3.21.1) (2023-06-15)


### Bug Fixes

* or-1747 do add detail link when there is no vCode for the gerelateerde vereniging ([8c48688](https://github.com/informatievlaanderen/association-registry/commit/8c486883cf5c9eb58387ec441aecc58402880384))

# [3.21.0](https://github.com/informatievlaanderen/association-registry/compare/v3.20.4...v3.21.0) (2023-06-15)


### Bug Fixes

* or-1717 fix workflow ([76681ca](https://github.com/informatievlaanderen/association-registry/commit/76681ca6752f7492bc481efc8815c4029faf457e))


### Features

* or-1717 copy publiek zoeken naar beheer zoeken ([8a9aacf](https://github.com/informatievlaanderen/association-registry/commit/8a9aacfece690f1dea239a488c5854be46cecc30))
* or-1717 remove facets from beheer zoeken ([ea4d1ec](https://github.com/informatievlaanderen/association-registry/commit/ea4d1ece88dbff63b5cc055fabe79445f62245cc))
* or-1717 update workflow ([587bfb3](https://github.com/informatievlaanderen/association-registry/commit/587bfb32f1d7d789c6b44ba08f5ab8832a8026c8))

## [3.20.4](https://github.com/informatievlaanderen/association-registry/compare/v3.20.3...v3.20.4) (2023-06-15)


### Bug Fixes

* or-1747 add detail link to gerelateerde vereniging ([b278f94](https://github.com/informatievlaanderen/association-registry/commit/b278f9426140b8f05fd5e741b13a4cef1383f706))

## [3.20.3](https://github.com/informatievlaanderen/association-registry/compare/v3.20.2...v3.20.3) (2023-06-14)


### Bug Fixes

* or-1762 add status 200 and location header in case of 200 to swagger documentation ([4218073](https://github.com/informatievlaanderen/association-registry/commit/42180730187369a10c398ef2fd4ae688926a6019))

## [3.20.2](https://github.com/informatievlaanderen/association-registry/compare/v3.20.1...v3.20.2) (2023-06-13)


### Bug Fixes

* or-1762 correct location header of duplicate KBO response ([747b865](https://github.com/informatievlaanderen/association-registry/commit/747b865497d467d56d78580b32ee08ae81d904c1))

## [3.20.1](https://github.com/informatievlaanderen/association-registry/compare/v3.20.0...v3.20.1) (2023-06-13)


### Bug Fixes

* or-1757 add json ld context to responseExample of zoek in the public API ([d783348](https://github.com/informatievlaanderen/association-registry/commit/d783348a79a10680a2e54eda972a385c2a61077b))

# [3.20.0](https://github.com/informatievlaanderen/association-registry/compare/v3.19.0...v3.20.0) (2023-06-13)


### Features

* or-1701 add opt-out of publieke datastroom to basisgegevens of a vereniging ([b86bb97](https://github.com/informatievlaanderen/association-registry/commit/b86bb9721a681da13bbfa4e7c3bed13ec21e3d4c))

# [3.19.0](https://github.com/informatievlaanderen/association-registry/compare/v3.18.0...v3.19.0) (2023-06-12)


### Bug Fixes

* rename json ld context for zoeken in beheer API ([88a6ceb](https://github.com/informatievlaanderen/association-registry/commit/88a6ceb1faee429b1e5618433f6b2a73e1c54594))


### Features

* or-1757 add json ld context to beheer detail ([f479f1a](https://github.com/informatievlaanderen/association-registry/commit/f479f1aec02ac80031f266c14dd64d2e464846eb))
* or-1757 add Json-LD context to zoeken in public API ([8980d1b](https://github.com/informatievlaanderen/association-registry/commit/8980d1b0b4fd8b1bef1fdee82f30ca62084e9b8e))

# [3.18.0](https://github.com/informatievlaanderen/association-registry/compare/v3.17.1...v3.18.0) (2023-06-12)


### Bug Fixes

* or-1762 fix rebase errors ([4d9a2eb](https://github.com/informatievlaanderen/association-registry/commit/4d9a2eb5bd9a22dcd3385bac4c810d2a96067b07))


### Features

* or-1762 detect duplicates from kbo ([c02612d](https://github.com/informatievlaanderen/association-registry/commit/c02612d83a13434cf106fe91b0183b14fba6f555))

## [3.17.1](https://github.com/informatievlaanderen/association-registry/compare/v3.17.0...v3.17.1) (2023-06-12)


### Bug Fixes

* or-1747 add afdeling relaties to publiek detail projection ([03f27f2](https://github.com/informatievlaanderen/association-registry/commit/03f27f284ef7b71d9f93f76d4fb9dd93f1717eec))
* or-1747 add historiekGebeurtenis for moeder of AfdelingWerdGeregstreerd ([7c60e77](https://github.com/informatievlaanderen/association-registry/commit/7c60e774828ec2dd946d8717905bb943403ab50b))
* or-1747 correct BasisBeheerUri for verenigingen met rechtspersoonlijkheid ([6b3a855](https://github.com/informatievlaanderen/association-registry/commit/6b3a855e26af6ea001773e6ad0b369d3204fbedf))

# [3.17.0](https://github.com/informatievlaanderen/association-registry/compare/v3.16.0...v3.17.0) (2023-06-08)


### Features

* or-1747 add relatie to moeder when afdelingWerdGeregistreerd ([9bc6cf8](https://github.com/informatievlaanderen/association-registry/commit/9bc6cf8a2a8a6994d61a1bfd3c65b2b810f29099))
* or-1747 use batchSize of 1 to prevent missing updates ([77c7aba](https://github.com/informatievlaanderen/association-registry/commit/77c7abaf15aed4f27beb545ccedf61f97dfdc7ea))

# [3.16.0](https://github.com/informatievlaanderen/association-registry/compare/v3.15.1...v3.16.0) (2023-06-07)


### Features

* or-1715 add duplicate detection to RegistreerAfdeling ([fe55a2b](https://github.com/informatievlaanderen/association-registry/commit/fe55a2bc0ef250df5d4fb3b35a519c5078ca90ee))

## [3.15.1](https://github.com/informatievlaanderen/association-registry/compare/v3.15.0...v3.15.1) (2023-06-06)


### Bug Fixes

* or-1715 add ACM projection for AfdelingWerdGeregistreerd event ([14002c4](https://github.com/informatievlaanderen/association-registry/commit/14002c4a7986583ea6793515652a65211917d1ce))

# [3.15.0](https://github.com/informatievlaanderen/association-registry/compare/v3.14.0...v3.15.0) (2023-06-06)


### Features

* or-1715 add relaties to publiek ([24e3005](https://github.com/informatievlaanderen/association-registry/commit/24e30056cd075ab6d8dbd275cc2e46d2ea69b232))
* or-1715 expand relation with more info on AndereVereniging ([7f0956c](https://github.com/informatievlaanderen/association-registry/commit/7f0956c11cbb4b278f84eef2d3446b3f755dc018))
* or-1715 registreer afdeling ([0fbc544](https://github.com/informatievlaanderen/association-registry/commit/0fbc54458351a0efdefe95ada48c92e17f249649))

# [3.14.0](https://github.com/informatievlaanderen/association-registry/compare/v3.13.0...v3.14.0) (2023-06-02)


### Features

* or-1696 remove insz from event data when VertegenwoordigerWerdVerwijderd ([e9cb944](https://github.com/informatievlaanderen/association-registry/commit/e9cb944bcac6e98baf67ef2b71674e01e2513c92))


### Reverts

* Revert "build(deps): bump slackapi/slack-github-action from 1.23.0 to 1.24.0" ([57a50e4](https://github.com/informatievlaanderen/association-registry/commit/57a50e420b1fc6df27954c0d1f88bf54be2c77cd))

# [3.13.0](https://github.com/informatievlaanderen/association-registry/compare/v3.12.0...v3.13.0) (2023-06-01)


### Features

* or-1696 remove insz from historiek ([521b140](https://github.com/informatievlaanderen/association-registry/commit/521b14020c27ea6c1cdae4f3c784e6f5e5cd0ed8))

# [3.12.0](https://github.com/informatievlaanderen/association-registry/compare/v3.11.0...v3.12.0) (2023-05-31)


### Features

* or-1760 allow voornaam en achternaam when creating a vertegenwoordiger ([570cb8f](https://github.com/informatievlaanderen/association-registry/commit/570cb8fb24a4d0cdaa0084e2900b2771168bc223))

# [3.11.0](https://github.com/informatievlaanderen/association-registry/compare/v3.10.0...v3.11.0) (2023-05-31)


### Features

* or-1725 add exception message when action is started on wrong verenigingstype ([68b954b](https://github.com/informatievlaanderen/association-registry/commit/68b954b74465df8651e45e9d5d4d7f2c3a90c4c1))

# [3.10.0](https://github.com/informatievlaanderen/association-registry/compare/v3.9.0...v3.10.0) (2023-05-30)


### Features

* or-1696 remove insz from beheerd detail ([0907a67](https://github.com/informatievlaanderen/association-registry/commit/0907a67ba62053132c2cdcdc4d6fde9172824022))

# [3.9.0](https://github.com/informatievlaanderen/association-registry/compare/v3.8.0...v3.9.0) (2023-05-30)


### Features

* or-1725 add tests for new code ([cfcd67e](https://github.com/informatievlaanderen/association-registry/commit/cfcd67e1589098cdb0e6cec894a04fade3e7d38e))
* or-1725 WIP splits feitelijke ven rechtspersoonlijkheid ([c5068a0](https://github.com/informatievlaanderen/association-registry/commit/c5068a08fbd5f73501f0164f914067970612443e))

# [3.8.0](https://github.com/informatievlaanderen/association-registry/compare/v3.7.0...v3.8.0) (2023-05-30)


### Features

* or-1758 remove license from admin api ([1343327](https://github.com/informatievlaanderen/association-registry/commit/13433272d883bdffe1ee93f044490238a88e951f))

# [3.7.0](https://github.com/informatievlaanderen/association-registry/compare/v3.6.0...v3.7.0) (2023-05-23)


### Features

* or-1702 add KBO basisgegevens fields to the WerdGeregistreerd event with hardcoded or empty values ([4428fb0](https://github.com/informatievlaanderen/association-registry/commit/4428fb0e34c29e55ff145ceddcf8755f4e6749b4))

# [3.6.0](https://github.com/informatievlaanderen/association-registry/compare/v3.5.0...v3.6.0) (2023-05-22)


### Bug Fixes

* or-1702 revert experimental code ([d36f102](https://github.com/informatievlaanderen/association-registry/commit/d36f102c8d9f2affb755d1af7668592ddd487d17))


### Features

* or-1702 registreer from kbo ([effaf43](https://github.com/informatievlaanderen/association-registry/commit/effaf4372ab9aee56e7aa313a163169d91aeb1ee))


### Reverts

* Revert "Revert "feat: or-1702 registreer from kbo"" ([ec3f2b0](https://github.com/informatievlaanderen/association-registry/commit/ec3f2b0176aff0ee54fd9350c280dba3bbc5f266))
* Revert "feat: or-1702 registreer from kbo" ([7700531](https://github.com/informatievlaanderen/association-registry/commit/77005316ef678beb997f5b2c68b1b7a27b89bcf2))

# [3.5.0](https://github.com/informatievlaanderen/association-registry/compare/v3.4.5...v3.5.0) (2023-05-16)


### Bug Fixes

* or-1704 add detail examples ([2b08860](https://github.com/informatievlaanderen/association-registry/commit/2b088601768abf3d8bb34126db3e12bcddeb2e32))
* or-1704 fix typo ([dfafb86](https://github.com/informatievlaanderen/association-registry/commit/dfafb86f1c140e809ffb9efcc5b19123bd5e953c))


### Features

* or-1704 add verenigingstype to projections ([737450b](https://github.com/informatievlaanderen/association-registry/commit/737450b7f2bab642c68376636bf51329f733ca73))
* or-1704 remove kbo number from feitelijke vereniging ([a89e9e8](https://github.com/informatievlaanderen/association-registry/commit/a89e9e8427fc2e8515bdd0bccee61bae0ea6bdb2))
* or-1704 rename event to FeitelijkeVerenigingWerdGeregistreerd ([455e957](https://github.com/informatievlaanderen/association-registry/commit/455e9574a45e6a462fba35a85a19dadb10bb1e84))
* or-1704 rename everything to FeitelijkeVerenigingWerdGeregistreerd ([4b9ce86](https://github.com/informatievlaanderen/association-registry/commit/4b9ce869df9b336f842c32a7a886e1a15fd33f33))

## [3.4.5](https://github.com/informatievlaanderen/association-registry/compare/v3.4.4...v3.4.5) (2023-05-09)


### Bug Fixes

* or-1699 make historiek message uniform ([461e5de](https://github.com/informatievlaanderen/association-registry/commit/461e5dee09cb35f1cbde1ef183fd6b1b14dd27ba))

## [3.4.4](https://github.com/informatievlaanderen/association-registry/compare/v3.4.3...v3.4.4) (2023-05-08)


### Bug Fixes

* or-1699 show naam and voornaam in historiek projection ([9477b76](https://github.com/informatievlaanderen/association-registry/commit/9477b7676174366e4b296f22de6445693b92964d))

## [3.4.3](https://github.com/informatievlaanderen/association-registry/compare/v3.4.2...v3.4.3) (2023-05-08)


### Bug Fixes

* or-1713 add middleware for UnexpectedAggregateVersion ([ba41527](https://github.com/informatievlaanderen/association-registry/commit/ba41527b3e2dc7be122b59c4564b78c91034c70c))

## [3.4.2](https://github.com/informatievlaanderen/association-registry/compare/v3.4.1...v3.4.2) (2023-05-08)


### Bug Fixes

* or-1710 add 412 response code to api documentation for contactgegevens and vertegenwoordigers ([0435472](https://github.com/informatievlaanderen/association-registry/commit/04354722c23efe79cce817318874c884d4c27125))

## [3.4.1](https://github.com/informatievlaanderen/association-registry/compare/v3.4.0...v3.4.1) (2023-05-04)


### Bug Fixes

* or-1699 add missing api documentation ([fbbcae3](https://github.com/informatievlaanderen/association-registry/commit/fbbcae32b63f3644b135695cd3fe1a2f68532dcc))

# [3.4.0](https://github.com/informatievlaanderen/association-registry/compare/v3.3.0...v3.4.0) (2023-05-04)


### Features

* or-1678 add the initiator in the header for http verbs post, put and patch ([f4a6248](https://github.com/informatievlaanderen/association-registry/commit/f4a624820a266b35feced0fb0e1279f2386f4009))

# [3.3.0](https://github.com/informatievlaanderen/association-registry/compare/v3.2.0...v3.3.0) (2023-05-04)


### Features

* or-1699 Patch endpoint vertegenwoordigers ([0d22cf2](https://github.com/informatievlaanderen/association-registry/commit/0d22cf25f2b3201058df8084d2ebea4380e6d785))

# [3.2.0](https://github.com/informatievlaanderen/association-registry/compare/v3.1.0...v3.2.0) (2023-05-04)


### Features

* or-1706 add pre-build step to workflow ([9953dbe](https://github.com/informatievlaanderen/association-registry/commit/9953dbe7402f9ae44452fd92a78ec5cf6bfc1886))

# [3.1.0](https://github.com/informatievlaanderen/association-registry/compare/v3.0.1...v3.1.0) (2023-05-03)


### Features

* or-1706 use auto type load mode, but don't optimize ([ce2e6b1](https://github.com/informatievlaanderen/association-registry/commit/ce2e6b1aa2004e2ebcf454d9816f297f1597beac))

## [3.0.1](https://github.com/informatievlaanderen/association-registry/compare/v3.0.0...v3.0.1) (2023-05-03)


### Reverts

* Revert "feat: or-1706 optimize artifact flow for marten" ([06ac1b4](https://github.com/informatievlaanderen/association-registry/commit/06ac1b4f78d2578d4740ec9a7a784d03826c05e8))

# [3.0.0](https://github.com/informatievlaanderen/association-registry/compare/v2.10.2...v3.0.0) (2023-05-03)


### Features

* or-1678 move initiator field from request to vr-initiator header ([a83e76c](https://github.com/informatievlaanderen/association-registry/commit/a83e76cd50f47d3ecad8d1b64b2a43e0bbdb835d))
* or-1706 optimize artifact flow for marten ([51686bb](https://github.com/informatievlaanderen/association-registry/commit/51686bbaf7c5c99fd9669a0985c9fa85f62413d2))


### BREAKING CHANGES

* requests without vr-initiator header will fail
validation.

The initiator field in the request will be ignored.

## [2.10.2](https://github.com/informatievlaanderen/association-registry/compare/v2.10.1...v2.10.2) (2023-04-27)

## [2.10.1](https://github.com/informatievlaanderen/association-registry/compare/v2.10.0...v2.10.1) (2023-04-27)


### Bug Fixes

* or-1683 fix example namespace ([98ed8cb](https://github.com/informatievlaanderen/association-registry/commit/98ed8cbb2b8234109c4a11286bc9d8a30307d8de))

# [2.10.0](https://github.com/informatievlaanderen/association-registry/compare/v2.9.0...v2.10.0) (2023-04-27)


### Features

* or-1698 validate initiator ([eb0d9c7](https://github.com/informatievlaanderen/association-registry/commit/eb0d9c73b3b45e9fd3c1a5750e7181d303d78b34))

# [2.9.0](https://github.com/informatievlaanderen/association-registry/compare/v2.8.1...v2.9.0) (2023-04-26)


### Bug Fixes

* or-1697 add telefoon to vertegenwoordiger detail ([2949edd](https://github.com/informatievlaanderen/association-registry/commit/2949edd8c312376d8ccc487af63c1a650d3478c7))
* or-1697 add voornaam and achternaam to vertegenwoordiger from magda service ([5aa9acc](https://github.com/informatievlaanderen/association-registry/commit/5aa9accd0d1c0d3408431a05c709bf81ea021a88))


### Features

* or-1698 allow vertegenwoordiger to be removed from a vereniging ([89b6386](https://github.com/informatievlaanderen/association-registry/commit/89b6386909e82c73686e3e454aa75dc5c630164d))

## [2.8.1](https://github.com/informatievlaanderen/association-registry/compare/v2.8.0...v2.8.1) (2023-04-26)


### Bug Fixes

* or-1683 add summary documentation to acm api and beheer api where it was missing ([6382e28](https://github.com/informatievlaanderen/association-registry/commit/6382e28adfd277b8cf2055838a2863c855936348))

# [2.8.0](https://github.com/informatievlaanderen/association-registry/compare/v2.7.0...v2.8.0) (2023-04-26)


### Features

* or-1697 add validation ([6f11d37](https://github.com/informatievlaanderen/association-registry/commit/6f11d3725483e1283b9b3d81ce45d20ddb2661e9))
* or-1697 allow adding a new vertegenwoordiger to vereniging ([1b107e5](https://github.com/informatievlaanderen/association-registry/commit/1b107e5972891b827b4225eb6f00148e6542bdba))
* or-1697 update acm projection with added vertegenwoordiger ([29bbd33](https://github.com/informatievlaanderen/association-registry/commit/29bbd33b848dadf499da48c82e9dc48a25dd9405))

# [2.7.0](https://github.com/informatievlaanderen/association-registry/compare/v2.6.1...v2.7.0) (2023-04-26)


### Features

* or-1676 rework intro for public api ([8cfb6b9](https://github.com/informatievlaanderen/association-registry/commit/8cfb6b9dbeacccb8e22b81936778d207d99015f0))

## [2.6.1](https://github.com/informatievlaanderen/association-registry/compare/v2.6.0...v2.6.1) (2023-04-25)


### Bug Fixes

* or-1692 modified publiek zoeken to also always show hoofdlocatie field and also always show isPrimair field for contactgegevens ([15a25e1](https://github.com/informatievlaanderen/association-registry/commit/15a25e1adc5b398b88163d897f561017b0c9a677))

# [2.6.0](https://github.com/informatievlaanderen/association-registry/compare/v2.5.5...v2.6.0) (2023-04-25)


### Features

* or-1695 use local identifier i/o insz to identify vertegenwoordigers ([fa36d7b](https://github.com/informatievlaanderen/association-registry/commit/fa36d7b99e0d120bbc41bf621b68453284d06b14))

## [2.5.5](https://github.com/informatievlaanderen/association-registry/compare/v2.5.4...v2.5.5) (2023-04-25)


### Bug Fixes

* or-1683 add documentation for metadata fields in zoeken ([271c2da](https://github.com/informatievlaanderen/association-registry/commit/271c2da9c35a2f5623dbcf57e4528f8dcbb3bb98))

## [2.5.4](https://github.com/informatievlaanderen/association-registry/compare/v2.5.3...v2.5.4) (2023-04-25)


### Bug Fixes

* or-1676 add more indents in intro ([14f8351](https://github.com/informatievlaanderen/association-registry/commit/14f835153bb2d75db0b4ced1bfe8ca633093d2a4))

## [2.5.3](https://github.com/informatievlaanderen/association-registry/compare/v2.5.2...v2.5.3) (2023-04-24)


### Bug Fixes

* or-1683 add clarification of the codes van de hoofdactiviteitenVerenigingsloket ([fd10fc1](https://github.com/informatievlaanderen/association-registry/commit/fd10fc1525ac1d51736175bbae1f6f6ef41d3420))
* or-1683 add default pargination params ([f210eca](https://github.com/informatievlaanderen/association-registry/commit/f210eca57ffef0b622b95a14a77504420c0d2207))
* or-1683 add documentation to ACM an Publiek zoeken/hoofdactiviteiten ([cff230a](https://github.com/informatievlaanderen/association-registry/commit/cff230a10d5a0d4f9396bb51af251870f12e8cc4))
* or-1683 Add the clarification that we expect a list of codes for the HoofdactiviteitenVerenigingsloket ([b70f272](https://github.com/informatievlaanderen/association-registry/commit/b70f272177b14468f3b5473dc643d232992a176e))
* or-1683 make all necessary changes to the API documentation of publiek and beheer ([77151eb](https://github.com/informatievlaanderen/association-registry/commit/77151eb79d860fa4aa049dc4b5c2968bab7c2ae4))
* or-1683 modify description of property MogelijkeDuplicateVerenigingen ([970d9d4](https://github.com/informatievlaanderen/association-registry/commit/970d9d4323464405f745b7fe186bb84c47407c76))
* or-1683 readded problemdetails usings ([209dbad](https://github.com/informatievlaanderen/association-registry/commit/209dbad812b429321b603842abbb6d8fbec62f0c))

## [2.5.2](https://github.com/informatievlaanderen/association-registry/compare/v2.5.1...v2.5.2) (2023-04-24)


### Bug Fixes

* or-1676 remove script from api documentation ([609ea9c](https://github.com/informatievlaanderen/association-registry/commit/609ea9c13f08abb3d1b1ba604546fcc33846e33c))

## [2.5.1](https://github.com/informatievlaanderen/association-registry/compare/v2.5.0...v2.5.1) (2023-04-24)


### Bug Fixes

* or-1694 modify request validation to allow for updating only hoofdactiviteiten ([240fe77](https://github.com/informatievlaanderen/association-registry/commit/240fe774ec976f2bf57d343ebab281df8dcd581a))

# [2.5.0](https://github.com/informatievlaanderen/association-registry/compare/v2.4.1...v2.5.0) (2023-04-24)


### Bug Fixes

* or-1694 fix typos ([70eae35](https://github.com/informatievlaanderen/association-registry/commit/70eae3598c2b6432e3cb46a22137b93fa8c092a3))


### Features

* or-1694 allow PUT hoofdactiviteitVerenigingsloket ([d173528](https://github.com/informatievlaanderen/association-registry/commit/d173528ebc23015cf619242ccc9754cd90eb8eb7))
* or-1694 remove tryCatch and fix test ([df443fa](https://github.com/informatievlaanderen/association-registry/commit/df443fa4d31b300c601a5ea56798cab3d6c3877e))
* or-1694 update projecties ([dcf72a6](https://github.com/informatievlaanderen/association-registry/commit/dcf72a62d6716a0fd0bf6727cff6dd9f56e8e3af))

## [2.4.1](https://github.com/informatievlaanderen/association-registry/compare/v2.4.0...v2.4.1) (2023-04-24)


### Bug Fixes

* or-1692 add hoofdlocatie property also when the value is false ([c365fb8](https://github.com/informatievlaanderen/association-registry/commit/c365fb8eb9b2bb2e514860def187e01056ed3448))

# [2.4.0](https://github.com/informatievlaanderen/association-registry/compare/v2.3.2...v2.4.0) (2023-04-24)


### Bug Fixes

* or-1676 clarify and correct documentation ([a3e284b](https://github.com/informatievlaanderen/association-registry/commit/a3e284b4d623205ef012c745ab38fad0cf1d8928))


### Features

* OR-1676 fix huge spacing between documentation sections ([84d2bf4](https://github.com/informatievlaanderen/association-registry/commit/84d2bf46cb8b3244810f0575628589cdf615fd38))
* OR-1676 remove redundant sentence ([4c65e10](https://github.com/informatievlaanderen/association-registry/commit/4c65e106b117e02b4dc073c8ebb22595409a8f1e))
* OR-1676 replace moet ([03e3d1c](https://github.com/informatievlaanderen/association-registry/commit/03e3d1cc7ed70d34f18b3a8a481bf0eaa0f37b79))
* OR-1676 replace u by je ([c12a406](https://github.com/informatievlaanderen/association-registry/commit/c12a4069465ba20ef33c76df3a0574c8622d3478))

## [2.3.2](https://github.com/informatievlaanderen/association-registry/compare/v2.3.1...v2.3.2) (2023-04-19)


### Bug Fixes

* or-1631 error responses now all use the same types in beheer API ([585f027](https://github.com/informatievlaanderen/association-registry/commit/585f0277e61ca628c3f4cf6cf72c711a476e95c6))

## [2.3.1](https://github.com/informatievlaanderen/association-registry/compare/v2.3.0...v2.3.1) (2023-04-19)


### Bug Fixes

* or-1641 replace historiek data objects with events ([32bda32](https://github.com/informatievlaanderen/association-registry/commit/32bda32979049b764e05316d0eb1e66b9356ffa3))
* or-1641 use scenario without contactgegevens to test verwijderContactgegevenWithUnknownId ([204a5c7](https://github.com/informatievlaanderen/association-registry/commit/204a5c73b29c1ff8efea4dee952321f4d7fa645a))

# [2.3.0](https://github.com/informatievlaanderen/association-registry/compare/v2.2.0...v2.3.0) (2023-04-19)


### Bug Fixes

* or-1676 reduce huge margins in public api docs ([14be45b](https://github.com/informatievlaanderen/association-registry/commit/14be45b82e93a47e353342b47b0d13189c08f86a))


### Features

* OR-1266 add list of possible exceptions ([043f049](https://github.com/informatievlaanderen/association-registry/commit/043f04911f15f988abefd2dff0a94a22fed61e8b))
* OR-1266 roll back margins fix; add break after Foutmeldingen ([310b742](https://github.com/informatievlaanderen/association-registry/commit/310b74275bb8deed3f7be9fde94d4100b3ba49f6))
* or-1676 add apiDocs config to ACM api ([0f2af52](https://github.com/informatievlaanderen/association-registry/commit/0f2af523377fafcff58530900edf5d266b923179))
* or-1676 add info around api keys to public api docs ([58cf20b](https://github.com/informatievlaanderen/association-registry/commit/58cf20b4036eb06a240386c4e68d49c4edfd5559))
* OR-1676 add license to public api docs ([223749e](https://github.com/informatievlaanderen/association-registry/commit/223749e9f4bbd9b35261b6e714f2f33def81de0a))
* OR-1676 add settings to test projects ([6c1c3c7](https://github.com/informatievlaanderen/association-registry/commit/6c1c3c7db86b22c40fd5ffe44bc186e1b18ebeb1))
* or-1676 add swagger config to appsettings ([3dfc522](https://github.com/informatievlaanderen/association-registry/commit/3dfc522a23e7301f4e05a2095c285af4c1d07925))

# [2.2.0](https://github.com/informatievlaanderen/association-registry/compare/v2.1.3...v2.2.0) (2023-04-18)


### Bug Fixes

* or-1683 use classes for response in favor of records ([440cee9](https://github.com/informatievlaanderen/association-registry/commit/440cee9451e48f1b328bc4264aa0981b52eba9bd))


### Features

* or-1683 add documentation to all endpoint requests and responses where it was missing ([fa727b2](https://github.com/informatievlaanderen/association-registry/commit/fa727b213cc5a38b106fe963a650784d520b270d))

## [2.1.3](https://github.com/informatievlaanderen/association-registry/compare/v2.1.2...v2.1.3) (2023-04-18)


### Bug Fixes

* or-1689 fix typos in descriptions of Hoofdactiviteiten ([538837b](https://github.com/informatievlaanderen/association-registry/commit/538837bd44a734d8267d2421afcd6b10e22ad4d2))

## [2.1.2](https://github.com/informatievlaanderen/association-registry/compare/v2.1.1...v2.1.2) (2023-04-18)


### Bug Fixes

* or-1681 no error on create ([07f16a7](https://github.com/informatievlaanderen/association-registry/commit/07f16a7fac5134297267f545f77b5e9fbee9f821))

## [2.1.1](https://github.com/informatievlaanderen/association-registry/compare/v2.1.0...v2.1.1) (2023-04-18)


### Bug Fixes

* or-1681 modify all projections to return empty string when there is no value instead of null ([abe84b2](https://github.com/informatievlaanderen/association-registry/commit/abe84b2c9396e9de85870e5c2e807023104b1b39))

# [2.1.0](https://github.com/informatievlaanderen/association-registry/compare/v2.0.1...v2.1.0) (2023-04-17)


### Features

* or-1680 rework contactgegevens for vertegenwoordigers ([7262012](https://github.com/informatievlaanderen/association-registry/commit/72620120f8b428101eceec57b19dee90d41aaf9a))

## [2.0.1](https://github.com/informatievlaanderen/association-registry/compare/v2.0.0...v2.0.1) (2023-04-17)


### Bug Fixes

* or-1682 add StartdatumMustNotBeInFuture rule to wijzigStartdatum ([637371d](https://github.com/informatievlaanderen/association-registry/commit/637371d1eabcb5e6f0ccb2807d5ebc92377aad82))
* or-1682 modify Startdatum to empty results in empty Startdatum in beheer detail ([1f7ed10](https://github.com/informatievlaanderen/association-registry/commit/1f7ed10accf359f10f94e561dd90ae542fc5dc1e))
* or-1682 replace publishAsync with InvokeAsync to remove versioning issue when applying changes to the search projection ([7f18545](https://github.com/informatievlaanderen/association-registry/commit/7f18545b1c8d293a8f2df1da2a887e3feac57f98))

# [2.0.0](https://github.com/informatievlaanderen/association-registry/compare/v1.146.0...v2.0.0) (2023-04-17)


### Bug Fixes

* **beheer, publiek:** or-1685 rename omschrijving to beschrijving ([6276b5c](https://github.com/informatievlaanderen/association-registry/commit/6276b5ceb05d3c83e3fa8a17899c4cfaeb6bed27))


### BREAKING CHANGES

* **beheer, publiek:** Contactgegevens - Omschrijving was renamed to Beschrijving.

# [1.146.0](https://github.com/informatievlaanderen/association-registry/compare/v1.145.5...v1.146.0) (2023-04-14)


### Bug Fixes

* or-1682 revert solutionInfo.cs ([8581c8b](https://github.com/informatievlaanderen/association-registry/commit/8581c8b5f0cc048f58106280b6cbd36f1beebbdf))


### Features

* or-1682 startdatum to be internaly nullable ([35215a5](https://github.com/informatievlaanderen/association-registry/commit/35215a5818663a8ce9fc38f46c36352144d27c58))

## [1.145.5](https://github.com/informatievlaanderen/association-registry/compare/v1.145.4...v1.145.5) (2023-04-11)


### Bug Fixes

* or-1648 add request validation on contactgegeven for Waarde which must not be empty ([c560564](https://github.com/informatievlaanderen/association-registry/commit/c560564f254f0b41ef07f6e1001482c73e2e1523))

## [1.145.4](https://github.com/informatievlaanderen/association-registry/compare/v1.145.3...v1.145.4) (2023-04-11)


### Bug Fixes

* or-1647 onbekendContactgegeven to domainException ([0c6ef27](https://github.com/informatievlaanderen/association-registry/commit/0c6ef2740919518d99a3d93424827b58054fb3a7))

## [1.145.3](https://github.com/informatievlaanderen/association-registry/compare/v1.145.2...v1.145.3) (2023-04-07)


### Bug Fixes

* or-1648 correctly validate patch request ([7bf2339](https://github.com/informatievlaanderen/association-registry/commit/7bf23392316c9e5f17859126d816eb95c60f065b))

## [1.145.2](https://github.com/informatievlaanderen/association-registry/compare/v1.145.1...v1.145.2) (2023-04-06)


### Bug Fixes

* or-1648 404 if entity not found ([ce84b1c](https://github.com/informatievlaanderen/association-registry/commit/ce84b1c0965187958295a339ceb8fdd384ad7326))

## [1.145.1](https://github.com/informatievlaanderen/association-registry/compare/v1.145.0...v1.145.1) (2023-04-06)


### Bug Fixes

* or-1648 process feedback ([52a1979](https://github.com/informatievlaanderen/association-registry/commit/52a1979ccdc8ff1f05a3a74684716c655ad97489))

# [1.145.0](https://github.com/informatievlaanderen/association-registry/compare/v1.144.0...v1.145.0) (2023-04-05)


### Bug Fixes

* add validation to contacgegevens ([fca7ff4](https://github.com/informatievlaanderen/association-registry/commit/fca7ff4cc715cafc52cefc59d416a1b25c219302))
* or-1646 fix some issues with headers ([6654d24](https://github.com/informatievlaanderen/association-registry/commit/6654d24a30e771ca1d1fcdc447e1c4fad6a2da23))
* or-1653 fix unit tests (does not work) ([d77e315](https://github.com/informatievlaanderen/association-registry/commit/d77e315e2fed37150b7f524f7ca7e5d80f2a9100))
* or-1653 prevent duplicates in contactgegevens ([8d3fa3d](https://github.com/informatievlaanderen/association-registry/commit/8d3fa3d57840c32d219f1680984da759a4319c18))
* or-1653 rebase fixes ([58655af](https://github.com/informatievlaanderen/association-registry/commit/58655aff8d19cc99d6cf282456f24bf1d3154042))


### Features

* or-1653 group contactgegevens controllers ([9249952](https://github.com/informatievlaanderen/association-registry/commit/9249952d9e134239fcc313dd478b42ebe16db424))
* or-1653 group contactgegevens operations in openapi ([e58e986](https://github.com/informatievlaanderen/association-registry/commit/e58e986e19d494a4b51cffd690c339824bfbb2d1))
* or-1653 wip convert enum to class ([ec18161](https://github.com/informatievlaanderen/association-registry/commit/ec1816148a70cd5a7aea970a0a3f93e3a6aebbbc))

# [1.144.0](https://github.com/informatievlaanderen/association-registry/compare/v1.143.0...v1.144.0) (2023-04-04)


### Features

* or-1647 verwijder contactgegeven ([f988e3f](https://github.com/informatievlaanderen/association-registry/commit/f988e3f62d90e7ad7cf21d992c1055992f768e43))

# [1.143.0](https://github.com/informatievlaanderen/association-registry/compare/v1.142.0...v1.143.0) (2023-04-03)


### Bug Fixes

* or-1653 revert more tests ([4df0ff4](https://github.com/informatievlaanderen/association-registry/commit/4df0ff4dcd6f8ddfd66fbd149581659b53b749d4))
* or-1653 revert tests for voegContactgegevenToe ([5bcd93f](https://github.com/informatievlaanderen/association-registry/commit/5bcd93f3d142336de8cdaa390f7e0407a45e96cc))


### Features

* or-1653 use contactgegevens in registreer and remove contactInfo ([6f0d852](https://github.com/informatievlaanderen/association-registry/commit/6f0d8522269307a1dc1547f912f87ec1128fa2a0))

# [1.142.0](https://github.com/informatievlaanderen/association-registry/compare/v1.141.4...v1.142.0) (2023-03-30)


### Features

* or-1646 add publiek detail contactgegeven ([dfe8b1b](https://github.com/informatievlaanderen/association-registry/commit/dfe8b1b0e06f6688dd37c8e91d7faa29f97f7b96))
* or-1646 fix docs and use enum in request ([7b89c37](https://github.com/informatievlaanderen/association-registry/commit/7b89c3754ba016cad27af91c26e8696be9c3e4df))
* or-1646 put event in historiek data ([6b918ea](https://github.com/informatievlaanderen/association-registry/commit/6b918ea96fa57e3a8e2278ea0d291fe884600e18))
* or-1646 rebase ([c482e2c](https://github.com/informatievlaanderen/association-registry/commit/c482e2c1acf2c9af775478b487c2db10106b9550))
* or-1646 voeg contactgegeven toe ([5712f8f](https://github.com/informatievlaanderen/association-registry/commit/5712f8fb683df21cf932e3cb8d229268be1e3e3c))

## [1.141.4](https://github.com/informatievlaanderen/association-registry/compare/v1.141.3...v1.141.4) (2023-03-29)


### Bug Fixes

* remove pack from build.fsx ([f14af1e](https://github.com/informatievlaanderen/association-registry/commit/f14af1e034c1901c0583472f22f17a42ff0ccdd5))
* remove pack_solution dep ([b1bd237](https://github.com/informatievlaanderen/association-registry/commit/b1bd2373d9a3bb80a67e178accaec94769adbc95))

## [1.141.3](https://github.com/informatievlaanderen/association-registry/compare/v1.141.2...v1.141.3) (2023-03-29)


### Bug Fixes

* force build and deploy ([e04e3cb](https://github.com/informatievlaanderen/association-registry/commit/e04e3cbb00df9799b4a42ec5ba44cb1dded5d644))

## [1.141.2](https://github.com/informatievlaanderen/association-registry/compare/v1.141.1...v1.141.2) (2023-03-28)


### Bug Fixes

* or-1645 startDatum verwijderen results in null data in historiek ([ea2a124](https://github.com/informatievlaanderen/association-registry/commit/ea2a12438bb8c81f5316aa75cf7527ad0a03eae4))

## [1.141.1](https://github.com/informatievlaanderen/association-registry/compare/v1.141.0...v1.141.1) (2023-03-28)


### Bug Fixes

* remove comma ([5ce0e11](https://github.com/informatievlaanderen/association-registry/commit/5ce0e11b1b18f4b8ab3f250e3771f7da580fa536))

# [1.141.0](https://github.com/informatievlaanderen/association-registry/compare/v1.140.1...v1.141.0) (2023-03-23)


### Features

* or-1645 add data to historiek ([ccde734](https://github.com/informatievlaanderen/association-registry/commit/ccde734756aa0236346f76a2825802afb5814bab))
* or-1645 add eventnaam to historiek ([532c5a7](https://github.com/informatievlaanderen/association-registry/commit/532c5a7e2d0bc72e7d120c8cae011e860a1e0fd6))
* or-1645 make korte beschrijving historiek uniform with other events ([ce36524](https://github.com/informatievlaanderen/association-registry/commit/ce36524c1158e40274296469c1485cf1941ce1d6))
* or-1645 update historiek messages ([d02948b](https://github.com/informatievlaanderen/association-registry/commit/d02948b7caedc8def8644733b1c201f6a27091a4))

## [1.140.1](https://github.com/informatievlaanderen/association-registry/compare/v1.140.0...v1.140.1) (2023-03-21)


### Bug Fixes

* or-1617 use geregistreerd io aangemaakt ([32b5b00](https://github.com/informatievlaanderen/association-registry/commit/32b5b00ddca9049b782870a4e90b5e806138d66c))

# [1.140.0](https://github.com/informatievlaanderen/association-registry/compare/v1.139.0...v1.140.0) (2023-03-21)


### Features

* or-1617 rework some test ([50179d0](https://github.com/informatievlaanderen/association-registry/commit/50179d0ce4908a0720443b3a4a5a1ac23095fb0a))

# [1.139.0](https://github.com/informatievlaanderen/association-registry/compare/v1.138.1...v1.139.0) (2023-03-20)


### Features

* or-1617 add history mesage for primairContactInfo ([99a3e49](https://github.com/informatievlaanderen/association-registry/commit/99a3e49b4dd67d56ac4b5186c0f0e4384de94080))
* or-1617 change historiek message for registreer and wijzigNaam ([e81cec1](https://github.com/informatievlaanderen/association-registry/commit/e81cec110a046771bb2c3147b73ac8455be3a820))
* or-1617 change historiek message for wijzig korte naam ([f339c7b](https://github.com/informatievlaanderen/association-registry/commit/f339c7b7a89c8437a51a0420128f65d67f284c13))
* or-1617 change history message for all events ([80aa186](https://github.com/informatievlaanderen/association-registry/commit/80aa186d935d5dbd01bb9fd4ef7e0ef819940050))
* or-1617 change history message for contactInfo ([42cc8c4](https://github.com/informatievlaanderen/association-registry/commit/42cc8c4342a0169eb0ab97a997d25c9ad3cc9bea))
* or-1617 cleanup ([dd11aea](https://github.com/informatievlaanderen/association-registry/commit/dd11aea172830a8609d89905e36386a71c602e73))
* or-1617 fix integration test ([5b356d5](https://github.com/informatievlaanderen/association-registry/commit/5b356d56c3b0e83dc6de968df7f5897db227506c))
* or-1617 update test format ([2f640c1](https://github.com/informatievlaanderen/association-registry/commit/2f640c1f079ab5c11163e5cea26db5d8cd458b0f))

## [1.138.1](https://github.com/informatievlaanderen/association-registry/compare/v1.138.0...v1.138.1) (2023-03-17)


### Bug Fixes

* or-1638 make sure null is saved when passing empty startdatum ([4941254](https://github.com/informatievlaanderen/association-registry/commit/4941254973a98cf5d012c8601d7b3c1e5a23bd42))

# [1.138.0](https://github.com/informatievlaanderen/association-registry/compare/v1.137.2...v1.138.0) (2023-03-17)


### Bug Fixes

* or-1636 fix typo ([6cd8472](https://github.com/informatievlaanderen/association-registry/commit/6cd84720047b4eb61f37cf1f6eb1c59a32e8707b))
* or-1636 fix typos ([d30b347](https://github.com/informatievlaanderen/association-registry/commit/d30b3476816455f35faab6b6b3aecb25e2ac89fa))
* OR-1639 fix typos ([260765e](https://github.com/informatievlaanderen/association-registry/commit/260765e1830e25d3a37819a97ceb1b24fb483163))


### Features

* or-1641 cleanup tests ([ce9f305](https://github.com/informatievlaanderen/association-registry/commit/ce9f305a4163046031f623aad70f743b7d0701a2))

## [1.137.2](https://github.com/informatievlaanderen/association-registry/compare/v1.137.1...v1.137.2) (2023-03-16)


### Bug Fixes

* or-1632 don't return event if no changes happen ([b2fffcd](https://github.com/informatievlaanderen/association-registry/commit/b2fffcda5cab917083b56cdb6a91b55359547c7b))

## [1.137.1](https://github.com/informatievlaanderen/association-registry/compare/v1.137.0...v1.137.1) (2023-03-16)


### Bug Fixes

* remove unnecessary ctor ([3543b4c](https://github.com/informatievlaanderen/association-registry/commit/3543b4caa5b20f2ba0119688f75b10192d53b307))

# [1.137.0](https://github.com/informatievlaanderen/association-registry/compare/v1.136.0...v1.137.0) (2023-03-16)


### Features

* or-1404 trigger again ([058292d](https://github.com/informatievlaanderen/association-registry/commit/058292d2d6faa314ef200b58ddfd87f79935f7fb))

# [1.136.0](https://github.com/informatievlaanderen/association-registry/compare/v1.135.0...v1.136.0) (2023-03-16)


### Features

* or-1404 allow modifications to contact info ([bc21d78](https://github.com/informatievlaanderen/association-registry/commit/bc21d789f9b9d1865f6e042ffb9bc849a54bf711))

# [1.135.0](https://github.com/informatievlaanderen/association-registry/compare/v1.134.0...v1.135.0) (2023-03-14)


### Features

* or-1632 cleanup ([ef315ca](https://github.com/informatievlaanderen/association-registry/commit/ef315cab5831974f5627bec2af4e6a8ae953ac30))
* or-1632 update sequence and version on contactinfoLijstGewijzigd ([beb5552](https://github.com/informatievlaanderen/association-registry/commit/beb5552402f3c3db13457d8852aaaee949134596))

# [1.134.0](https://github.com/informatievlaanderen/association-registry/compare/v1.133.0...v1.134.0) (2023-03-14)


### Features

* or-1632 allow removal of contactInfo ([9e2f69b](https://github.com/informatievlaanderen/association-registry/commit/9e2f69b7c076298052720cc9b7c1b4d6f11da84d))

# [1.133.0](https://github.com/informatievlaanderen/association-registry/compare/v1.132.0...v1.133.0) (2023-03-14)


### Features

* or-1633 add validation for contactInfoLijst ([a4d08be](https://github.com/informatievlaanderen/association-registry/commit/a4d08beb186ad036f224fea9710dae0195438c1c))

# [1.132.0](https://github.com/informatievlaanderen/association-registry/compare/v1.131.2...v1.132.0) (2023-03-14)


### Features

* or-1633 add contact info to request examples ([9844a74](https://github.com/informatievlaanderen/association-registry/commit/9844a74c207020f0eafb0ca996877987e3b4baad))
* or-1633 allow addition of contact info ([0ce9082](https://github.com/informatievlaanderen/association-registry/commit/0ce90822e0cd525fd4d4174ad29237a31c804ebb))

## [1.131.2](https://github.com/informatievlaanderen/association-registry/compare/v1.131.1...v1.131.2) (2023-03-13)


### Bug Fixes

* or-1635 add domain validation description to startdatum for wijzig basisgegevens ([d885bea](https://github.com/informatievlaanderen/association-registry/commit/d885beae256f370eea02d20de9ab873205350dfa))

## [1.131.1](https://github.com/informatievlaanderen/association-registry/compare/v1.131.0...v1.131.1) (2023-03-09)


### Bug Fixes

* or-1424 fix flaky test ([db1ca2f](https://github.com/informatievlaanderen/association-registry/commit/db1ca2fdc14cef6eddea5639f6c9ec009137ed51))
* or-1424 fix validation + complete documentation ([da0848b](https://github.com/informatievlaanderen/association-registry/commit/da0848b6b6aa41679ef3b68d52c3c456bad0d563))

# [1.131.0](https://github.com/informatievlaanderen/association-registry/compare/v1.130.0...v1.131.0) (2023-03-07)


### Bug Fixes

* or-1424 rm duplicate file ([602de44](https://github.com/informatievlaanderen/association-registry/commit/602de446db35528b7945786578b6cb5e3496b4ab))
* or-1424 roll back .net version ([e98a82b](https://github.com/informatievlaanderen/association-registry/commit/e98a82b977bb909f39654edfa4733545b787de0b))


### Features

* or-1424 add startdatum to patch call ([c944f35](https://github.com/informatievlaanderen/association-registry/commit/c944f35f8c7f614e82f1bfd9b5d9c13a20435668))
* or-1424 introduce NullOrEmpty ([0c8d82f](https://github.com/informatievlaanderen/association-registry/commit/0c8d82f4479744fb95a2214a28a5904e37c1ece3))
* or-1424 rename Startdatum ([f0a93ea](https://github.com/informatievlaanderen/association-registry/commit/f0a93eaff8b7dcecd018fb52d537a0433428a4a7))
* or-1424 update projecties ([94acfcc](https://github.com/informatievlaanderen/association-registry/commit/94acfcc059b9d9345c8c9e2ae5b1580a9fc45fd0))
* OR-1556 add docs for 409 header (and a few improvements) ([3a8c86b](https://github.com/informatievlaanderen/association-registry/commit/3a8c86bf67683ea896d5e2a3cfb191f0dc3ee8d6))

# [1.130.0](https://github.com/informatievlaanderen/association-registry/compare/v1.129.0...v1.130.0) (2023-03-02)


### Features

* or-1614 correction public documantation href ([1f1bdcc](https://github.com/informatievlaanderen/association-registry/commit/1f1bdcc7a04d3c803884cbd3c89a4d696ebad410))

# [1.129.0](https://github.com/informatievlaanderen/association-registry/compare/v1.128.0...v1.129.0) (2023-03-02)


### Features

* or-1614 add header for bevestigingsToken ([5d0b3d1](https://github.com/informatievlaanderen/association-registry/commit/5d0b3d18dcac60067079fc3749f312160b213c4c))
* or-1614 bad request if hash if faulty ([5fac380](https://github.com/informatievlaanderen/association-registry/commit/5fac38059d8e8f67bb96397105513d06100adb3b))
* or-1614 fix for tests ([691fd71](https://github.com/informatievlaanderen/association-registry/commit/691fd7162c59951bb6227bf702b298ad3f8ecd7e))

# [1.128.0](https://github.com/informatievlaanderen/association-registry/compare/v1.127.0...v1.128.0) (2023-03-01)


### Features

* OR-1556 detect potential duplicates ([4ddd048](https://github.com/informatievlaanderen/association-registry/commit/4ddd0486d0800fc10e5b567adb814273cf0be2a8))

# [1.127.0](https://github.com/informatievlaanderen/association-registry/compare/v1.126.0...v1.127.0) (2023-02-23)


### Features

* or-1597 add headers to swaggerdocs ([86274a8](https://github.com/informatievlaanderen/association-registry/commit/86274a801941ac26347cd3d1fc793ae69275a218))
* or-1597 pull swagger in extention methods ([41ace43](https://github.com/informatievlaanderen/association-registry/commit/41ace43ec1f908ba6930824ef3e729979095bdaf))
* or-1597 remove comments ([d17c0fb](https://github.com/informatievlaanderen/association-registry/commit/d17c0fbc07344c9fae33a9b3a95e76f6f33349f8))

# [1.126.0](https://github.com/informatievlaanderen/association-registry/compare/v1.125.0...v1.126.0) (2023-02-22)


### Features

* or-1412 add JsonReaderExceptionHandler ([60f18e9](https://github.com/informatievlaanderen/association-registry/commit/60f18e9404aa40cf57fd676044fcc84207b817fe))

# [1.125.0](https://github.com/informatievlaanderen/association-registry/compare/v1.124.1...v1.125.0) (2023-02-22)


### Bug Fixes

* or-1413 fix broken tests ([f059868](https://github.com/informatievlaanderen/association-registry/commit/f0598687da7ebad94e7951026d8ffb3dbb0c3c0d))


### Features

* or-1413 throw exception if duplicate properties in json request filter ([937ea6c](https://github.com/informatievlaanderen/association-registry/commit/937ea6c16183fba56aff92235b1fddee16944e12))

## [1.124.1](https://github.com/informatievlaanderen/association-registry/compare/v1.124.0...v1.124.1) (2023-02-21)


### Bug Fixes

* or-1567 remove bus from adres when no busnummer is present ([760475f](https://github.com/informatievlaanderen/association-registry/commit/760475f7481a0867ba0c294a67182fb119b00085))

# [1.124.0](https://github.com/informatievlaanderen/association-registry/compare/v1.123.0...v1.124.0) (2023-02-21)


### Features

* or-1412 trigger deploy ([23f4580](https://github.com/informatievlaanderen/association-registry/commit/23f4580c21f3e779d7e30d6c91c3fddb477427db))

# [1.123.0](https://github.com/informatievlaanderen/association-registry/compare/v1.122.0...v1.123.0) (2023-02-21)


### Bug Fixes

* or-1412 make email case insensitive ([1985366](https://github.com/informatievlaanderen/association-registry/commit/1985366b6c6e140877f7d04c4ffa77c04e490ec9))


### Features

* or-1400 make VCode in public detail case insentitive ([99ec77d](https://github.com/informatievlaanderen/association-registry/commit/99ec77d77b6bf450ec86e2c6cbe515022d6ab705))

# [1.122.0](https://github.com/informatievlaanderen/association-registry/compare/v1.121.2...v1.122.0) (2023-02-21)


### Bug Fixes

* or-1412 modify email validation to be less strict ([490c195](https://github.com/informatievlaanderen/association-registry/commit/490c1950ffbcb9f2b6f12b6dc52d1308798c6e8f))
* or-1412 update documentation of registreer vereniging ([6aa7460](https://github.com/informatievlaanderen/association-registry/commit/6aa746083852e257b182ffe2010e40db32d30632))
* or-1412 update documentation of registreer vereniging ([cd0ee9b](https://github.com/informatievlaanderen/association-registry/commit/cd0ee9b2c8bc651bf8098832cb37559e624a21c5))


### Features

* or-1412 add validation for contactinfo parts ([131090a](https://github.com/informatievlaanderen/association-registry/commit/131090a7eba89634a3317f806710d174c6f58a1d))
* or-1412 simplify email regex and use Url for website and social media ([72b8e43](https://github.com/informatievlaanderen/association-registry/commit/72b8e43d3d4f2222646c877b8b0ffc3e80d3c522))

## [1.121.2](https://github.com/informatievlaanderen/association-registry/compare/v1.121.1...v1.121.2) (2023-02-21)


### Bug Fixes

* or-1579 map PrimairContactInfo in beheer detail ([3cf2878](https://github.com/informatievlaanderen/association-registry/commit/3cf2878ca425599380dee4e54cb6dd4f131938ad))

## [1.121.1](https://github.com/informatievlaanderen/association-registry/compare/v1.121.0...v1.121.1) (2023-02-21)


### Bug Fixes

* or-1579 add primaryContactInfo to DTO object ([78f370a](https://github.com/informatievlaanderen/association-registry/commit/78f370a5477e711018e65a53e4de196cf6dc054d))

# [1.121.0](https://github.com/informatievlaanderen/association-registry/compare/v1.120.0...v1.121.0) (2023-02-20)


### Features

* or-1414 make Contactnaam unique ([bf538e7](https://github.com/informatievlaanderen/association-registry/commit/bf538e7941e7b9fd12b0944c75172f4577a25e15))

# [1.120.0](https://github.com/informatievlaanderen/association-registry/compare/v1.119.0...v1.120.0) (2023-02-20)


### Features

* or-1414 make Contactnaam required ([134b702](https://github.com/informatievlaanderen/association-registry/commit/134b702af71a1e933feac450ff2f9cae98db7059))

# [1.119.0](https://github.com/informatievlaanderen/association-registry/compare/v1.118.5...v1.119.0) (2023-02-20)


### Features

* or-1579 add primairContactInfo ([f5acad0](https://github.com/informatievlaanderen/association-registry/commit/f5acad076763eb2cdd60092962451d5960d3be0b))

## [1.118.5](https://github.com/informatievlaanderen/association-registry/compare/v1.118.4...v1.118.5) (2023-02-16)


### Bug Fixes

* or-1319 missed rename ([45b7f9f](https://github.com/informatievlaanderen/association-registry/commit/45b7f9f012364f0a4897a827f210e20eb6cd5b92))

## [1.118.4](https://github.com/informatievlaanderen/association-registry/compare/v1.118.3...v1.118.4) (2023-02-16)


### Bug Fixes

* or-1319 missed rename ([e903806](https://github.com/informatievlaanderen/association-registry/commit/e903806824abe5bbf2469b8aa2a0dfc96acbd97b))

## [1.118.3](https://github.com/informatievlaanderen/association-registry/compare/v1.118.2...v1.118.3) (2023-02-16)


### Bug Fixes

* or-1319 more renames ([b58ce48](https://github.com/informatievlaanderen/association-registry/commit/b58ce485dcfc48fafe597fe31e9c92307dd71b98))

## [1.118.2](https://github.com/informatievlaanderen/association-registry/compare/v1.118.1...v1.118.2) (2023-02-16)


### Bug Fixes

* or-1319 fix typo ([7fa60ea](https://github.com/informatievlaanderen/association-registry/commit/7fa60ea8ef41a2e28d831e59d3dd455cb03619b9))

## [1.118.1](https://github.com/informatievlaanderen/association-registry/compare/v1.118.0...v1.118.1) (2023-02-16)


### Bug Fixes

* or-1319 make vereniging serializable ([92db1e6](https://github.com/informatievlaanderen/association-registry/commit/92db1e6331b6a2205cebf759d5bc67565e501b04))

# [1.118.0](https://github.com/informatievlaanderen/association-registry/compare/v1.117.0...v1.118.0) (2023-02-16)


### Features

* or-1570 rename to hoofdactiviteitenVerenigingsloket ([39bfbec](https://github.com/informatievlaanderen/association-registry/commit/39bfbec127864a12d1f34f81657130a104359a3d))
* or-1592 add hoofdactiviteiten endpoint ([ac42e3a](https://github.com/informatievlaanderen/association-registry/commit/ac42e3a021deaee5ef7e272d65d07e45a510c1d9))

# [1.117.0](https://github.com/informatievlaanderen/association-registry/compare/v1.116.2...v1.117.0) (2023-02-15)


### Features

* or-1319 add acm projection - verenigingPerVergtegenwoordiger ([d1fb7fd](https://github.com/informatievlaanderen/association-registry/commit/d1fb7fdc8dc6ce3e5ed73c8d14e64a4e8fde1ca1))
* or-1319 clarify and clean up ([13537b3](https://github.com/informatievlaanderen/association-registry/commit/13537b30e078f86b184d11c64882710f277fd1ac))
* or-1570 add hoofdactiviteiten to registreer ([ae3c17f](https://github.com/informatievlaanderen/association-registry/commit/ae3c17f6dc4838cce0d581ce2a43a66a10edb10b))

## [1.116.2](https://github.com/informatievlaanderen/association-registry/compare/v1.116.1...v1.116.2) (2023-02-07)


### Bug Fixes

* or-1591 expect version to be current + nr of events ([26ee4be](https://github.com/informatievlaanderen/association-registry/commit/26ee4be44534693ca368592b45c71ebb68e789a6))

## [1.116.1](https://github.com/informatievlaanderen/association-registry/compare/v1.116.0...v1.116.1) (2023-02-03)


### Bug Fixes

* or-1580 allow anonymous on root path ([3451d64](https://github.com/informatievlaanderen/association-registry/commit/3451d648bae3619e0419a6a6de32b62a9a492c7b))

# [1.116.0](https://github.com/informatievlaanderen/association-registry/compare/v1.115.0...v1.116.0) (2023-02-02)


### Features

* or-1364 reabse to main ([8f619bf](https://github.com/informatievlaanderen/association-registry/commit/8f619bf2b95dc013401cafe4192220bf29a395de))
* or-1364 require authorization for admin api ([fa99fdc](https://github.com/informatievlaanderen/association-registry/commit/fa99fdca0a6d75e6c616825faab9ece146ca1495))

# [1.115.0](https://github.com/informatievlaanderen/association-registry/compare/v1.114.1...v1.115.0) (2023-02-02)


### Features

* or-1576 add vertegenwoordiger domain service ([c7977e5](https://github.com/informatievlaanderen/association-registry/commit/c7977e50eff5c3cf32a4c05aee93f6c5acd445e1))

## [1.114.1](https://github.com/informatievlaanderen/association-registry/compare/v1.114.0...v1.114.1) (2023-02-01)


### Bug Fixes

* or-1575 add validation rule for invalid characters in Insz ([d0bb9d4](https://github.com/informatievlaanderen/association-registry/commit/d0bb9d43557197fb3c6424b9f0e56d4c7ad26afa))

# [1.114.0](https://github.com/informatievlaanderen/association-registry/compare/v1.113.0...v1.114.0) (2023-02-01)


### Features

* or-1397 add contactgegevens to vertegenwoordiger ([6b258e7](https://github.com/informatievlaanderen/association-registry/commit/6b258e7077d883fe163de09c8f3ced3db90f09c9))

# [1.113.0](https://github.com/informatievlaanderen/association-registry/compare/v1.112.0...v1.113.0) (2023-02-01)


### Bug Fixes

* or-1575 add datamember to vertegenwoordiger properties ([11aba1d](https://github.com/informatievlaanderen/association-registry/commit/11aba1d93cba31de88289b80103df402d1dc7986))
* or-1575 make domain exceptions inherit from DomainException ([90472da](https://github.com/informatievlaanderen/association-registry/commit/90472dacf2bc86fc4c2b9d8e03cd4b1e2533ce7c))


### Features

* or-1575 ensure unique insz within vereniging ([ef5a46d](https://github.com/informatievlaanderen/association-registry/commit/ef5a46d92f565259701742af35f235205c8f6692))
* or-1575 validate insz ([7077aa1](https://github.com/informatievlaanderen/association-registry/commit/7077aa1257e0dd2a12155e1b631c0cecfa832112))
* or-1575 validate vertegenwoordigers for single primaryContact ([e78a5ae](https://github.com/informatievlaanderen/association-registry/commit/e78a5aed8fc8ce11b24f3dfb831847f12b8f6070))

# [1.112.0](https://github.com/informatievlaanderen/association-registry/compare/v1.111.1...v1.112.0) (2023-01-31)


### Bug Fixes

* or-1369 add handling for unparsable request when registreer ([f332cdb](https://github.com/informatievlaanderen/association-registry/commit/f332cdb18ff63eae6e27be6dccddd44b26b29bb4))


### Features

* or-1369 return badrequest when unparsable request ([2c47ee4](https://github.com/informatievlaanderen/association-registry/commit/2c47ee492ddbe881cd266149e1e87b97446a8ab8))

## [1.111.1](https://github.com/informatievlaanderen/association-registry/compare/v1.111.0...v1.111.1) (2023-01-31)


### Bug Fixes

* or-1369 add datamember to Vertegenwoordigers in request ([a25567f](https://github.com/informatievlaanderen/association-registry/commit/a25567f94b017d40218d34873c71716c0a2ab847))

# [1.111.0](https://github.com/informatievlaanderen/association-registry/compare/v1.110.0...v1.111.0) (2023-01-31)


### Features

* or-1369 add vertegenwoordiger with static naam ([c55b643](https://github.com/informatievlaanderen/association-registry/commit/c55b6430f611dd2eebe41be8b4861cff827d60a7))
* or-1369 rename rijksregisternummer to insz ([fefcdef](https://github.com/informatievlaanderen/association-registry/commit/fefcdefac56f7b7156705d1f75ca579e53faaea0))

# [1.110.0](https://github.com/informatievlaanderen/association-registry/compare/v1.109.2...v1.110.0) (2023-01-30)


### Bug Fixes

* or-1569 solve rebase issues ([ed66362](https://github.com/informatievlaanderen/association-registry/commit/ed6636220df4b6e6ccd81fce355fa2016e1244b5))


### Features

* or-1569 add controller unit test ([6c37c53](https://github.com/informatievlaanderen/association-registry/commit/6c37c537aa9d46c6b53368cc69bd56127516a7f2))
* or-1569 migrate command handler tests to new format ([115a1f5](https://github.com/informatievlaanderen/association-registry/commit/115a1f50844223a7876ef8ca2497b2794c740907))
* or-1569 migrate command handler tests to new format ([3a40d80](https://github.com/informatievlaanderen/association-registry/commit/3a40d806310f34ca867940e0720b147ca04f23cc))
* or-1569 use moq for repository ([2ade98d](https://github.com/informatievlaanderen/association-registry/commit/2ade98d792ec22b0fa6ba67942cff74ae738ae40))

## [1.109.2](https://github.com/informatievlaanderen/association-registry/compare/v1.109.1...v1.109.2) (2023-01-26)


### Bug Fixes

* or-1565: handle badhttprequestexception as bad request ([10f12a2](https://github.com/informatievlaanderen/association-registry/commit/10f12a255ca6b2c90df71c733c7bf9627cc938de))

## [1.109.1](https://github.com/informatievlaanderen/association-registry/compare/v1.109.0...v1.109.1) (2023-01-26)


### Bug Fixes

* or-1564 add namespace references ([b2c769b](https://github.com/informatievlaanderen/association-registry/commit/b2c769b22fc8fb1a56f35fa3991ddb9d87d70d36))
* or-1564 write tijdstip in correct format ([0b6010d](https://github.com/informatievlaanderen/association-registry/commit/0b6010d33b27b1d99e6fdd41d2c72ec57bbb0723))

# [1.109.0](https://github.com/informatievlaanderen/association-registry/compare/v1.108.0...v1.109.0) (2023-01-25)


### Bug Fixes

* or-1564 remove datumLaatsteAanpassing from VerenigingWerdGeregistreerd event and replace in projections by metadata.Tijdstip ([4a5b874](https://github.com/informatievlaanderen/association-registry/commit/4a5b874b482eb65d8a4008aa255853c950c75bc6))
* or-1565: handle etags more robustly ([f1c8a4e](https://github.com/informatievlaanderen/association-registry/commit/f1c8a4eb1dbb1ecf2e74a912154a5405f6208129))


### Features

* or-1564 fix projections laatste aanpassing ([9838e10](https://github.com/informatievlaanderen/association-registry/commit/9838e108e242e104759b3bc52fbdba6ebfa3b143))

# [1.108.0](https://github.com/informatievlaanderen/association-registry/compare/v1.107.0...v1.108.0) (2023-01-23)


### Features

* or-1558 add 2 new hoofdactiviteiten to the brolfeeder ([1ff6436](https://github.com/informatievlaanderen/association-registry/commit/1ff6436802ca93b17640100721b3ee3ade4cc214))

# [1.107.0](https://github.com/informatievlaanderen/association-registry/compare/v1.106.0...v1.107.0) (2023-01-23)


### Bug Fixes

* or-1564 use using for sessions ([64c9649](https://github.com/informatievlaanderen/association-registry/commit/64c9649c245b6d891b3525e58467a3f759405b69))


### Features

* or-1564 add projections ([7ba401e](https://github.com/informatievlaanderen/association-registry/commit/7ba401ecccd0c430f1a3d74a8c4cbed58f3df03c))
* or-1564 implement wijzig korte beschrijving without projections ([ae22394](https://github.com/informatievlaanderen/association-registry/commit/ae22394ccdc3d1c4fa3ba23af41e9da0a9f37729))

# [1.106.0](https://github.com/informatievlaanderen/association-registry/compare/v1.105.0...v1.106.0) (2023-01-23)


### Bug Fixes

* or-1565 dispose document store and sessions ([c6806c7](https://github.com/informatievlaanderen/association-registry/commit/c6806c70cb7ffadadc8c4e5162b18a52c4eaa8ee))
* or-1565 use assembly name without version for opentelemetry ([5dddd13](https://github.com/informatievlaanderen/association-registry/commit/5dddd1324f4a520e1c32efa66ba656974a638163))


### Features

* or-1565 add docs about if-match header ([eec2922](https://github.com/informatievlaanderen/association-registry/commit/eec29224d9e1173dbc93dd1936be53e8bd9bae70))
* or-1565 add tests to verify documentation ([b956254](https://github.com/informatievlaanderen/association-registry/commit/b9562543b0312e53b7cd9f179e733369743783eb))
* or-1565 allow concurrency checks ([022de6f](https://github.com/informatievlaanderen/association-registry/commit/022de6f1fba081378a5dc64d98b0a4c7ebe4aa3f))
* or-1565 move tests to adminApiFixture2 ([e6672c2](https://github.com/informatievlaanderen/association-registry/commit/e6672c2d2d5d70ac6388ad8a1b0364f5c1191a03))

# [1.105.0](https://github.com/informatievlaanderen/association-registry/compare/v1.104.0...v1.105.0) (2023-01-23)


### Bug Fixes

* or-1563 add validation on initiator ([0fff161](https://github.com/informatievlaanderen/association-registry/commit/0fff16149afdb63d5b42f5fc89dfdb83b5b8b859))
* or-1563 check that initiator is required ([4ae0ef0](https://github.com/informatievlaanderen/association-registry/commit/4ae0ef0b66a0cceae3078f748ff2da38756857c0))
* or-1563 don't crash on no events ([7be8906](https://github.com/informatievlaanderen/association-registry/commit/7be8906496b588d9ab3351b8059892d1e1c148fd))


### Features

* or-1363 add KorteNaamWerdGewijzigd including beheer projections ([25cfecc](https://github.com/informatievlaanderen/association-registry/commit/25cfecc61388c2db03c2d9b10d77ffff30720d6c))
* or-1563 add validation for patch kortenaam ([9bc409c](https://github.com/informatievlaanderen/association-registry/commit/9bc409cb94f8e09d30f205d30e395262123151e8))
* or-1563 handle korteNaamWerdGewijzigd in public projections ([41ea6e6](https://github.com/informatievlaanderen/association-registry/commit/41ea6e634198b8217672968ad7923806816abb3f))

# [1.104.0](https://github.com/informatievlaanderen/association-registry/compare/v1.103.0...v1.104.0) (2023-01-19)


### Bug Fixes

* or-1365 add Id property mapping to VCode in elastic search ([2b49929](https://github.com/informatievlaanderen/association-registry/commit/2b49929b1eee1d555cd8997d2c2c6778ceefe08d))


### Features

* or-1365 add wijzignaam to search ([4a8b905](https://github.com/informatievlaanderen/association-registry/commit/4a8b90539c05916390728be5d06a89fce4049549))

# [1.103.0](https://github.com/informatievlaanderen/association-registry/compare/v1.102.0...v1.103.0) (2023-01-18)


### Bug Fixes

* or-1365 fix warnigs ([08eba1f](https://github.com/informatievlaanderen/association-registry/commit/08eba1fa6a44ced065cf25fa3752855d3371feb1))


### Features

* or-1193 expand docs ([0638a84](https://github.com/informatievlaanderen/association-registry/commit/0638a8498275ea6f94bde892edc5f58decdcd28e))
* or-1365 add projections ([4407189](https://github.com/informatievlaanderen/association-registry/commit/44071897bc40a53f32d1fb3130026ea9195a4c22))
* or-1365 add sequence header in response ([08f2832](https://github.com/informatievlaanderen/association-registry/commit/08f2832cccc31b9ef5c112bfc5a36b4ff5417a0a))
* or-1365 allow wijzig naam ([d808564](https://github.com/informatievlaanderen/association-registry/commit/d808564a86e57475d9a10d1166b059a2d0a1cbf3))
* or-1365 ignore null naam ([1c8e524](https://github.com/informatievlaanderen/association-registry/commit/1c8e52462c1130ac909e851230287dc201655fab))
* or-1365 use testcontainer for postgresDb AdminApi ([c9ae1c3](https://github.com/informatievlaanderen/association-registry/commit/c9ae1c3208c5d771d263458f7083849d722a7de4))

# [1.102.0](https://github.com/informatievlaanderen/association-registry/compare/v1.101.5...v1.102.0) (2023-01-12)


### Features

* or-1415 elaborate on vr-sequence ([18021dd](https://github.com/informatievlaanderen/association-registry/commit/18021dd0ee945471757cd7bf1c2611c6dd0fb35e))

## [1.101.5](https://github.com/informatievlaanderen/association-registry/compare/v1.101.4...v1.101.5) (2023-01-12)

## [1.101.4](https://github.com/informatievlaanderen/association-registry/compare/v1.101.3...v1.101.4) (2023-01-12)

## [1.101.3](https://github.com/informatievlaanderen/association-registry/compare/v1.101.2...v1.101.3) (2023-01-12)


### Bug Fixes

* or-1551 rename locatie type to locatietype in search projection ([3e591be](https://github.com/informatievlaanderen/association-registry/commit/3e591be1c5a1cb801f2f67e60d52b6354003c668))

## [1.101.2](https://github.com/informatievlaanderen/association-registry/compare/v1.101.1...v1.101.2) (2023-01-12)


### Bug Fixes

* or-1551 always use locatieType ([2717e73](https://github.com/informatievlaanderen/association-registry/commit/2717e734fbc509b088ba79b0e85f73ed2fbd62c4))
* or-1551 correct hoofdlocatie to always be lower case ([8d564f8](https://github.com/informatievlaanderen/association-registry/commit/8d564f8e50e5994e3050e55c3c8a4dbeb094c11c))
* or-1551 rename locatieType to locatietype ([afd86fb](https://github.com/informatievlaanderen/association-registry/commit/afd86fb89702893e4899d3ab93b0c9a7b413986d))
* or-1551 renamed Id to VCode in ACM.Api ([5270a8b](https://github.com/informatievlaanderen/association-registry/commit/5270a8bd99b69ef4877a66e03bedc94a59a5f0cb))

## [1.101.1](https://github.com/informatievlaanderen/association-registry/compare/v1.101.0...v1.101.1) (2023-01-11)


### Bug Fixes

* fix typos ([917eaff](https://github.com/informatievlaanderen/association-registry/commit/917eaff6b53cb3bea0dbfc062fccaf8ff91f8519))

# [1.101.0](https://github.com/informatievlaanderen/association-registry/compare/v1.100.0...v1.101.0) (2023-01-11)


### Features

* or-1337 translate error messages ([ba3c129](https://github.com/informatievlaanderen/association-registry/commit/ba3c129a3795503c7b4f8ab58d9067809c9d33df))

# [1.100.0](https://github.com/informatievlaanderen/association-registry/compare/v1.99.0...v1.100.0) (2023-01-11)


### Features

* or-1297 use console lifetime ([35cea0d](https://github.com/informatievlaanderen/association-registry/commit/35cea0dadc8cdde6c31d814896526b2378072deb))

# [1.99.0](https://github.com/informatievlaanderen/association-registry/compare/v1.98.0...v1.99.0) (2023-01-11)


### Features

* or-1297 add health check ([c689a44](https://github.com/informatievlaanderen/association-registry/commit/c689a44b478adb2c1b1fd42bee0811db8bce5226))

# [1.98.0](https://github.com/informatievlaanderen/association-registry/compare/v1.97.0...v1.98.0) (2023-01-11)


### Features

* or-1297 add test to verify no exception is thrown when unhandled event is processed ([430c394](https://github.com/informatievlaanderen/association-registry/commit/430c3943a3510ac4f170bd83baa3da5d6d59a22c))

# [1.97.0](https://github.com/informatievlaanderen/association-registry/compare/v1.96.0...v1.97.0) (2023-01-10)


### Features

* or-1415 make expected sequence optional ([45b18f4](https://github.com/informatievlaanderen/association-registry/commit/45b18f426170718692db8ce058af09587a0119e8))

# [1.96.0](https://github.com/informatievlaanderen/association-registry/compare/v1.95.6...v1.96.0) (2023-01-10)


### Features

* or-1297 rename contacten; make sure projections don't interfere with eachother ([548b901](https://github.com/informatievlaanderen/association-registry/commit/548b901ec2bed938d2a7322e35ea8620d64b68c1))

## [1.95.6](https://github.com/informatievlaanderen/association-registry/compare/v1.95.5...v1.95.6) (2023-01-10)


### Bug Fixes

* remove dod.yml, rename main workflow ([782a74e](https://github.com/informatievlaanderen/association-registry/commit/782a74e0a4bdd834473f9958cb5c81cfc0e021a7))

## [1.95.5](https://github.com/informatievlaanderen/association-registry/compare/v1.95.4...v1.95.5) (2023-01-10)


### Bug Fixes

* remove sonar scanner from build, rename build to release ([9e3a56e](https://github.com/informatievlaanderen/association-registry/commit/9e3a56e84f09ad4fd26fc852d8626b2c0ab1bfbe))
* remove sonar scanner from build, rename build to release ([4a9657c](https://github.com/informatievlaanderen/association-registry/commit/4a9657cca17be735c62142448979d7ad912177d5))

## [1.95.4](https://github.com/informatievlaanderen/association-registry/compare/v1.95.3...v1.95.4) (2023-01-10)


### Bug Fixes

* add docker registry ([8ea23cc](https://github.com/informatievlaanderen/association-registry/commit/8ea23ccb9dacd0b0987bb217d19e7afd0d55a0fa))
* build acm api separately ([2602153](https://github.com/informatievlaanderen/association-registry/commit/2602153d5b4c54bc70e4ea2dad78a79b9d5d06e3))
* pass semver, build all via reusable ([6c7d4ae](https://github.com/informatievlaanderen/association-registry/commit/6c7d4ae48a1fefdfd3f0ea3e3bdaad1c8e71e980))
* reusable workflow depends on set-release ([bb73f77](https://github.com/informatievlaanderen/association-registry/commit/bb73f772a74e89c3464e55032a447dbbe06ef6a4))
* run all services ([6569511](https://github.com/informatievlaanderen/association-registry/commit/6569511619ef5312b1b972adc8f2310355f4ab2b))
* try reusable workflow ([4bf4492](https://github.com/informatievlaanderen/association-registry/commit/4bf44920b8b7307ee42700822c14bbdea74593b4))
* typo in artifact name ([b175606](https://github.com/informatievlaanderen/association-registry/commit/b175606f4c9db5021c8c945e7c5b3379f068f05f))
* use build targets ([039d3bd](https://github.com/informatievlaanderen/association-registry/commit/039d3bdbbd7b1ac745c7bd6d5d4d521924591283))
* use correct dist folder ([a2b949a](https://github.com/informatievlaanderen/association-registry/commit/a2b949a0a458c66217466928197599fbbe0e9a33))
* use correct path ([17ff060](https://github.com/informatievlaanderen/association-registry/commit/17ff06057537f4058b5be65211b05543c437aa5e))

## [1.95.3](https://github.com/informatievlaanderen/association-registry/compare/v1.95.2...v1.95.3) (2023-01-09)


### Bug Fixes

* echo next version during analyzeCommits ([65166b8](https://github.com/informatievlaanderen/association-registry/commit/65166b854a1e95ed61609fbdec7a8dbd954ff5a0))
* echo next version during generateNotes ([2dae4b6](https://github.com/informatievlaanderen/association-registry/commit/2dae4b6ed434e3a7f2147c484e39df07064670b2))
* set release version after dry-run ([1e90160](https://github.com/informatievlaanderen/association-registry/commit/1e90160edcadcc5af18757f4187b7b76f92153d2))
* try verify-release ([047e990](https://github.com/informatievlaanderen/association-registry/commit/047e990314a6736178406afc246d703896fb5218))


### Reverts

* Revert "fix: use --prepare" ([c7c744c](https://github.com/informatievlaanderen/association-registry/commit/c7c744c581ab0b897279cdba4b77246d6ba0c974))
* Revert "fix: move prepare steps to publish" ([39b6614](https://github.com/informatievlaanderen/association-registry/commit/39b6614627acd1c7c954a220e05aa2b1cb03fc21))

## [1.95.1](https://github.com/informatievlaanderen/association-registry/compare/v1.95.0...v1.95.1) (2023-01-09)


### Bug Fixes

* or-1297 use real logger ([7406e7a](https://github.com/informatievlaanderen/association-registry/commit/7406e7a37475525dc3ea3d36a758661bf5b1e66d))

# [1.95.0](https://github.com/informatievlaanderen/association-registry/compare/v1.94.0...v1.95.0) (2023-01-09)


### Features

* or-1193 make admin api work without vbr lib ([#141](https://github.com/informatievlaanderen/association-registry/issues/141)) ([6cd15c1](https://github.com/informatievlaanderen/association-registry/commit/6cd15c11e7a2f9b315a1ee25408a4813e36dc6fa))

# [1.94.0](https://github.com/informatievlaanderen/association-registry/compare/v1.93.0...v1.94.0) (2023-01-05)


### Features

* OR-1278 adjust namespaces ([de2af4c](https://github.com/informatievlaanderen/association-registry/commit/de2af4ca65bd96ec6debfabc1e54cc9eae8de518))
* OR-1278 flatten tests ([f3d021c](https://github.com/informatievlaanderen/association-registry/commit/f3d021c308ef792e9ebcf36f13596568ab4d2bff))
* OR-1278 restructure admin api ([569dea1](https://github.com/informatievlaanderen/association-registry/commit/569dea1db0882c31a6ca3209a46a80c94a8c2c93))
* OR-1278 restructure public api ([fe94415](https://github.com/informatievlaanderen/association-registry/commit/fe9441515450244edb9dccaf28d77dac817563cd))
* OR-1297 rename extensions ([b4cb84b](https://github.com/informatievlaanderen/association-registry/commit/b4cb84b04609999943ac813dc8345dd40b3e93d1))
* OR-1297 use wolverine in projections ([efb6b19](https://github.com/informatievlaanderen/association-registry/commit/efb6b1980de7648ab292a4d29cf8c81761924fdd))

# [1.93.0](https://github.com/informatievlaanderen/association-registry/compare/v1.92.0...v1.93.0) (2023-01-03)


### Features

* OR-1297 don't add port to host ([39f9790](https://github.com/informatievlaanderen/association-registry/commit/39f979045f77baf065906bf552df838f21deb813))

# [1.92.0](https://github.com/informatievlaanderen/association-registry/compare/v1.91.0...v1.92.0) (2023-01-03)


### Features

* OR-1297 add wolverine to tracing ([b02f6dc](https://github.com/informatievlaanderen/association-registry/commit/b02f6dcc436e3b1be69978cc6699d8ac325a2249))

# [1.91.0](https://github.com/informatievlaanderen/association-registry/compare/v1.90.0...v1.91.0) (2023-01-03)


### Features

* OR-1297 add rebuild functionality ([f8753db](https://github.com/informatievlaanderen/association-registry/commit/f8753db141717ae38c6df9ba5a29bd7ffa2e31d4))
* OR-1297 add some vbr code (maybe) ([4b6ccaa](https://github.com/informatievlaanderen/association-registry/commit/4b6ccaaee103c845fee13d95eba0cd721c3dbb08))
* OR-1297 move projections into projection host (tests working) ([d59635b](https://github.com/informatievlaanderen/association-registry/commit/d59635b23a27718d9e267dbf621bdb0d50510050))
* OR-1417 separate hoofdactiviteiten facets from querystring and use global filter ([b780d0c](https://github.com/informatievlaanderen/association-registry/commit/b780d0cce8864b215de9b49c4e3e494a8e88c98f))

# [1.90.0](https://github.com/informatievlaanderen/association-registry/compare/v1.89.0...v1.90.0) (2022-12-26)


### Features

* OR-1415 make location header absolute ([9a14e3e](https://github.com/informatievlaanderen/association-registry/commit/9a14e3e184e05b568fdf1fe33c58d894dbf76d92))
* OR-1415 return sequence ([a92f155](https://github.com/informatievlaanderen/association-registry/commit/a92f1551d3f22b51bef80c141b2079d8d92282bc))
* OR-1415 use sequence for Historiek ([e9d119e](https://github.com/informatievlaanderen/association-registry/commit/e9d119e43a74984623540e52ce24aa0f32a43bd5))
* OR-1415 use sequence to check precondition ([8d854a5](https://github.com/informatievlaanderen/association-registry/commit/8d854a55df0d8438bdb96b74964f2dd28200655c))

# [1.89.0](https://github.com/informatievlaanderen/association-registry/compare/v1.88.1...v1.89.0) (2022-12-23)


### Bug Fixes

* or-1330 increase waiting for stale data to 20 seconds ([b3a89cc](https://github.com/informatievlaanderen/association-registry/commit/b3a89cce2c57230ea1b10e540c8d2acbebce4a01))


### Features

* or-1330 add detail vereniging to beheer api ([a402678](https://github.com/informatievlaanderen/association-registry/commit/a402678717b4f111b0e22b8da4b30276d8b1fef6))

## [1.88.1](https://github.com/informatievlaanderen/association-registry/compare/v1.88.0...v1.88.1) (2022-12-23)


### Bug Fixes

* or-1406 fix double code for hoofdactiviteiten ([b65d76f](https://github.com/informatievlaanderen/association-registry/commit/b65d76fcd70b6e0b55cad3eaf883d456057da34b))

# [1.88.0](https://github.com/informatievlaanderen/association-registry/compare/v1.87.0...v1.88.0) (2022-12-22)


### Bug Fixes

* or-1278 match duplicate locations ([be75558](https://github.com/informatievlaanderen/association-registry/commit/be755586ccad25e83e25778f679a109adeb6cfb5))


### Features

* or-1276 add postcode and gemeente to search projection location ([3fe381d](https://github.com/informatievlaanderen/association-registry/commit/3fe381d39fc6a79c4487e615d4b395e9bede5908))

# [1.87.0](https://github.com/informatievlaanderen/association-registry/compare/v1.86.0...v1.87.0) (2022-12-22)


### Features

* or-1278 rename detail response to ContactInfoLijst ([60250cb](https://github.com/informatievlaanderen/association-registry/commit/60250cbc69db8c0c27de2194684eb44bbd8a3fbe))
* or-1406 replace hoofdactiviteiten list in brolfeeder ([f334bf6](https://github.com/informatievlaanderen/association-registry/commit/f334bf6405e7f9256afcca37c5adbbc0add62362))

# [1.86.0](https://github.com/informatievlaanderen/association-registry/compare/v1.85.0...v1.86.0) (2022-12-22)


### Features

* OR-1278 make new fields nullable ([c83ca3b](https://github.com/informatievlaanderen/association-registry/commit/c83ca3b2bb352438a043400de8ec62bcbecfb005))

# [1.85.0](https://github.com/informatievlaanderen/association-registry/compare/v1.84.0...v1.85.0) (2022-12-22)


### Features

* OR-1278 rename to ContactInfoLijst ([ce6c016](https://github.com/informatievlaanderen/association-registry/commit/ce6c016ed2dda1bbe38a0dc3ab3406cf07ea03ba))

# [1.84.0](https://github.com/informatievlaanderen/association-registry/compare/v1.83.0...v1.84.0) (2022-12-22)


### Features

* or-1276 add locatie to initial create ([95a7e0d](https://github.com/informatievlaanderen/association-registry/commit/95a7e0d4c53af5e60b3541b907f233aed8cb8df7))
* or-1276 remove WithActualData postfix ([555169f](https://github.com/informatievlaanderen/association-registry/commit/555169f8b9693c36ee4b49d58e024ecbaf3bf8e4))
* or-1276 rename mapping methods ([5e90302](https://github.com/informatievlaanderen/association-registry/commit/5e90302d40ea2256b0fa08b01085eefb3d7f0965))
* or-1278 refactor tests ([372eeee](https://github.com/informatievlaanderen/association-registry/commit/372eeee559e163639a100bc40de67a2ddbf94597))

# [1.83.0](https://github.com/informatievlaanderen/association-registry/compare/v1.82.0...v1.83.0) (2022-12-22)


### Bug Fixes

* or-1278 add environment variable to acm container ([f300d70](https://github.com/informatievlaanderen/association-registry/commit/f300d701839ad5dd023469d6504b1b173a9c2bfa))
* OR-1278 use correct config folder env var ([235422b](https://github.com/informatievlaanderen/association-registry/commit/235422bab3a7addcb65e930d32c0f45ad7d1b67e))


### Features

* or-1278 add comments to request ([dec255b](https://github.com/informatievlaanderen/association-registry/commit/dec255b6edf17030f507522d48247514219a49d8))
* OR-1278 add contactgegevens ([4afc6b0](https://github.com/informatievlaanderen/association-registry/commit/4afc6b01ccd49a96c8efc46d7a97d38d015f0a5e))
* OR-1278 add logs ([8baeb65](https://github.com/informatievlaanderen/association-registry/commit/8baeb6566773d0fe0769b353c4366a62dc9cf05d))
* OR-1278 add needs ([683518c](https://github.com/informatievlaanderen/association-registry/commit/683518c9c1263908f20fb630779f105b2bc0c36b))
* or-1278 add social media as contactInfo ([27ad76b](https://github.com/informatievlaanderen/association-registry/commit/27ad76b813503e105a33b6d9faaf35f38d9e2fc6))
* or-1278 add social media as contactInfo ([df74b11](https://github.com/informatievlaanderen/association-registry/commit/df74b1134f87edac8910e3aa45edce97d0f2438a))
* OR-1278 checkout in separate job ([3a52343](https://github.com/informatievlaanderen/association-registry/commit/3a52343b7691e0b455932012ea9830f5dd6e0f64))
* OR-1278 checkout in separate job ([19dcd11](https://github.com/informatievlaanderen/association-registry/commit/19dcd11bc29b9466b616cdb8f58671a9a44ca3d0))
* OR-1278 detach ([24b544e](https://github.com/informatievlaanderen/association-registry/commit/24b544e0d08421ca8f0883e70b82962316304896))
* or-1278 fix acm commands ([6cd4603](https://github.com/informatievlaanderen/association-registry/commit/6cd46033412d302864e0fee21f367229248d2286))
* OR-1278 list identityserver dirs ([cfbe7a4](https://github.com/informatievlaanderen/association-registry/commit/cfbe7a487870703a8ca346cc86a8afb1ddb90de1))
* OR-1278 list identityserver dirs ([1f92b10](https://github.com/informatievlaanderen/association-registry/commit/1f92b104f3df5cdf4b12bfc403516e7e91f76298))
* OR-1278 list identityserver dirs ([2e1a9b2](https://github.com/informatievlaanderen/association-registry/commit/2e1a9b201737b2267ca4f42fa7d6458cbf845cde))
* OR-1278 list identityserver dirs ([974acff](https://github.com/informatievlaanderen/association-registry/commit/974acff5c0cc77d9f593b8cb3bfc51a920e7d7fd))
* OR-1278 list identityserver dirs ([3d9ca63](https://github.com/informatievlaanderen/association-registry/commit/3d9ca63fe80ccb194efc27dd6a93249d8fd4c05c))
* OR-1278 log always ([1d72beb](https://github.com/informatievlaanderen/association-registry/commit/1d72bebaae346089d1003cf30ccf9408116189ec))
* OR-1278 output acm response ([8a07442](https://github.com/informatievlaanderen/association-registry/commit/8a07442ac16de70b47a742a9be47c1ce8655ae73))
* or-1278 remove 'actual data' for deatils ([f4d120b](https://github.com/informatievlaanderen/association-registry/commit/f4d120b1aebc3d3070cf9f06349d4ea829dfa3f6))
* or-1278 remove 'actual data' for deatils ([202b218](https://github.com/informatievlaanderen/association-registry/commit/202b21819dfba812dc5a449cbfe4a2f159a08972))
* OR-1278 remove mapping ([df49a54](https://github.com/informatievlaanderen/association-registry/commit/df49a54113e448ab73fa5f3769af455a34f5718b))
* OR-1278 remove static endpoints ([6f411e3](https://github.com/informatievlaanderen/association-registry/commit/6f411e39b3db54bf0a0d1b831875546a61cfb94f))
* OR-1278 rename TelefoonNummer to Telefoon ([7c8d6b2](https://github.com/informatievlaanderen/association-registry/commit/7c8d6b26a8ca3ccb35337282a3ec5671779c9128))
* OR-1278 run acm container and only that one ([1f91204](https://github.com/informatievlaanderen/association-registry/commit/1f912041e0de2c279415e2efcf8341bc6caf0600))
* OR-1278 run docker from bash ([3836abe](https://github.com/informatievlaanderen/association-registry/commit/3836abed785899abbd25431d557d0ec12bf891b5))
* OR-1278 run on selfhosted ([41cc8c5](https://github.com/informatievlaanderen/association-registry/commit/41cc8c5f02c88081322d25328a99d21c400b4235))
* OR-1278 run on selfhosted ([af35798](https://github.com/informatievlaanderen/association-registry/commit/af3579875b4204b0ccbd3a36f6ec49a64ebd1b5c))
* OR-1278 run on ubuntu-latest ([574af7e](https://github.com/informatievlaanderen/association-registry/commit/574af7e416dd9eabb0d99f6f34f785a104a63fc6))
* OR-1278 trim trailing slashes ([1fe6e99](https://github.com/informatievlaanderen/association-registry/commit/1fe6e99ad61fd63c86ac48c464d08febb3471f13))
* or-1278 update formating ([67b7c8f](https://github.com/informatievlaanderen/association-registry/commit/67b7c8f6c8cda469329d232fcae6a56993f832cc))
* OR-1278 update identity-server-fake img ([44c4b1a](https://github.com/informatievlaanderen/association-registry/commit/44c4b1acc435a21f2ceb859c850885147a73e718))
* OR-1278 update identity-server-fake img to 5d2dc68 ([8fd8f9e](https://github.com/informatievlaanderen/association-registry/commit/8fd8f9e94032db93538811ea4bacdf953e162b82))
* OR-1278 update identity-server-fake img to e52b719 ([ede000f](https://github.com/informatievlaanderen/association-registry/commit/ede000f0d02f45fe56d25755d3c3dab923c36b7e))
* OR-1278 use correct folder in docker ([16afb1f](https://github.com/informatievlaanderen/association-registry/commit/16afb1f9f0e8a8cc14aad9d3fd8f86eca37a127b))
* OR-1278 use parent folder ([5b8d3cc](https://github.com/informatievlaanderen/association-registry/commit/5b8d3cc60d0a84e288d6b8e4f3597aafe2684c62))
* OR-1278 use parent folder ([20e1400](https://github.com/informatievlaanderen/association-registry/commit/20e140062d03e6a8ed60ae9901b35badc8f6c12c))
* OR-1278 use tmp folder ([ce83e87](https://github.com/informatievlaanderen/association-registry/commit/ce83e8712352a7a61da1ca7bed7672f28117eca8))
* OR-1278 validate contact input ([788b0ea](https://github.com/informatievlaanderen/association-registry/commit/788b0eaf58f298d91e00f0bbbe624f5796004356))


### Reverts

* Revert "feat: OR-1278 run on ubuntu-latest" ([93cf117](https://github.com/informatievlaanderen/association-registry/commit/93cf11713fce29af014175ca48279d9513ee0290))
* Revert "feat: OR-1278 remove mapping" ([95d4d0a](https://github.com/informatievlaanderen/association-registry/commit/95d4d0a4ab0a1954cefe87258b078c550366aeca))

# [1.82.0](https://github.com/informatievlaanderen/association-registry/compare/v1.81.1...v1.82.0) (2022-12-14)


### Bug Fixes

* or-1190 add paket dependencies ([c82cb55](https://github.com/informatievlaanderen/association-registry/commit/c82cb55de1ebd37614f3b89e313c2f2b721a3cdc))


### Features

* or-1190 add otlp in all projects ([eb8560b](https://github.com/informatievlaanderen/association-registry/commit/eb8560b0972bd66cbb22a19ac08d084f5771506e))
* or-1190 npgsql telemetry ([5d8dfb7](https://github.com/informatievlaanderen/association-registry/commit/5d8dfb77d71912c0384b4490cc2c844e6645ec90))
* or-1190 provide simple otel-collector; don't log via otlp ([6e9ab64](https://github.com/informatievlaanderen/association-registry/commit/6e9ab644e67023849577e288a1960292eb4f8c59))

## [1.81.1](https://github.com/informatievlaanderen/association-registry/compare/v1.81.0...v1.81.1) (2022-12-13)


### Bug Fixes

* or-1310 correct Tijdstip ([8d33a33](https://github.com/informatievlaanderen/association-registry/commit/8d33a33f0f9c73c569b989fd66471cfdc0fcd9b8))
* or-1310 fix unknown vcode test ([5223b8c](https://github.com/informatievlaanderen/association-registry/commit/5223b8c4dce6d13d6b9212875531bff0e3503e40))
* or-1310 remove unneeded test code ([fdcf28c](https://github.com/informatievlaanderen/association-registry/commit/fdcf28cf9f8a644fb32fcbfbaa59d7fb2a50662d))
* or-1310 unknown vcode returns 404 ([94dd629](https://github.com/informatievlaanderen/association-registry/commit/94dd62982a633f29cab0ccd8bc7db58ba3778e26))

# [1.81.0](https://github.com/informatievlaanderen/association-registry/compare/v1.80.0...v1.81.0) (2022-12-13)


### Bug Fixes

* OR-1310 pass initiator to test request ([5eb8332](https://github.com/informatievlaanderen/association-registry/commit/5eb8332b0e1a046c2cc21638b97579b3eee7e6ee))
* or-1310 revert sdk ([7070487](https://github.com/informatievlaanderen/association-registry/commit/7070487bebc0954efb4d65f0a6fd260afd971180))
* or-1310 run on hosted ([4529002](https://github.com/informatievlaanderen/association-registry/commit/452900295bb380420a772522a423a3bf7355a151))
* or-1310 update db name ([144d5d1](https://github.com/informatievlaanderen/association-registry/commit/144d5d18522d83ffca0d90caff36af87d865cbdc))


### Features

* or-1310 add historiek for verenigingen ([e4b25a5](https://github.com/informatievlaanderen/association-registry/commit/e4b25a57e7209f7add24e423e6c8f5fd229dd974))
* or-1310 add root conn ([0daa408](https://github.com/informatievlaanderen/association-registry/commit/0daa4089dc93574428f710f2af6209445b1ae8cb))
* or-1310 deserialize tijdstip as string io datetime ([c007428](https://github.com/informatievlaanderen/association-registry/commit/c00742878587f13db8fe021f555ee5a926d076e0))
* or-1310 don't wait for postgres and use root conn ([72ee705](https://github.com/informatievlaanderen/association-registry/commit/72ee7055d08062d6719fd15cba311e6d259ce706))
* or-1310 revert some changes ([5abde27](https://github.com/informatievlaanderen/association-registry/commit/5abde270ee927807c2fc46403c0c2a3c918a3a81))
* or-1310 run daemon when not disabled ([f0ad0b8](https://github.com/informatievlaanderen/association-registry/commit/f0ad0b863b61f784416418e5cc7f6c6d53bdf62f))


### Reverts

* Revert "chore: or-1310 disable a bunch of tests" ([8bee38f](https://github.com/informatievlaanderen/association-registry/commit/8bee38f7362285da541e573acb2d59464e0e1c7a))

# [1.80.0](https://github.com/informatievlaanderen/association-registry/compare/v1.79.0...v1.80.0) (2022-12-09)


### Features

* or-1310 fix hasHeader ([6dda0eb](https://github.com/informatievlaanderen/association-registry/commit/6dda0eb598143be6cfa11e1f0a97538af8c5a026))

# [1.79.0](https://github.com/informatievlaanderen/association-registry/compare/v1.78.0...v1.79.0) (2022-12-08)


### Features

* or-1310 fix ternary ([f6b2ed2](https://github.com/informatievlaanderen/association-registry/commit/f6b2ed2ea73ba15f026d52afc5bf2d2d4fdb4f7e))

# [1.78.0](https://github.com/informatievlaanderen/association-registry/compare/v1.77.0...v1.78.0) (2022-12-08)


### Features

* or-1310 accept existence of events without initiator ([21d9c21](https://github.com/informatievlaanderen/association-registry/commit/21d9c212cbfcb83cb44c19f3efc2e090bca7c8f9))

# [1.77.0](https://github.com/informatievlaanderen/association-registry/compare/v1.76.0...v1.77.0) (2022-12-08)


### Features

* or-1310 add historiek projection and actual metadata ([8429543](https://github.com/informatievlaanderen/association-registry/commit/842954338151c6d6650a4ae48436f0e3c101fb52))
* or-1310 add test for metadata ([0093551](https://github.com/informatievlaanderen/association-registry/commit/00935512c386c30989058b5cc8e848c3cd5396f1))
* or-1310 add well-known media types ([11f676e](https://github.com/informatievlaanderen/association-registry/commit/11f676eda8c53b597394c927c9e7b536d006fa07))
* or-1310 enable headers ([0de16c3](https://github.com/informatievlaanderen/association-registry/commit/0de16c3d83d960236530e65226f8d29ec55c9949))
* or-1310 enable headers and add 404 ([ec9ff70](https://github.com/informatievlaanderen/association-registry/commit/ec9ff70d9f195890f0f009989303082bb332c683))
* or-1310 run daemon when not disabled ([238d6e9](https://github.com/informatievlaanderen/association-registry/commit/238d6e955dde1df818fe1d9e2dcd9641ed528ab7))


### Reverts

* Revert "feat: or-1310 add test for metadata" ([928a128](https://github.com/informatievlaanderen/association-registry/commit/928a128f6f6beb3da4829fadf672563afd4e89e0))

# [1.76.0](https://github.com/informatievlaanderen/association-registry/compare/v1.75.0...v1.76.0) (2022-12-08)


### Features

* or-1190 add opentelemetry ([44f9e6c](https://github.com/informatievlaanderen/association-registry/commit/44f9e6c7369712f8de1461248f972a8e5e81e3d3))

# [1.75.0](https://github.com/informatievlaanderen/association-registry/compare/v1.74.1...v1.75.0) (2022-12-08)


### Features

* or-1310 add metadata ([da57bf5](https://github.com/informatievlaanderen/association-registry/commit/da57bf5469c55286c8314641ba79afd689900681))
* or-1310 support nonnullable ref types ([98f9bae](https://github.com/informatievlaanderen/association-registry/commit/98f9baed3fc8c027242f5855ba3dcd77083e4f2d))

## [1.74.1](https://github.com/informatievlaanderen/association-registry/compare/v1.74.0...v1.74.1) (2022-12-05)


### Bug Fixes

* or-1376 empty kbonumber should not be validated ([4c1161c](https://github.com/informatievlaanderen/association-registry/commit/4c1161c04efc8492e58e862281a02874fedd1ee8))

# [1.74.0](https://github.com/informatievlaanderen/association-registry/compare/v1.73.0...v1.74.0) (2022-12-01)


### Features

* or-1338 fix issue with existing data ([e03a3e2](https://github.com/informatievlaanderen/association-registry/commit/e03a3e2eeb02412284343ef4dea3bc6cafb45b46))

# [1.73.0](https://github.com/informatievlaanderen/association-registry/compare/v1.72.0...v1.73.0) (2022-11-30)


### Features

* or-1338 add variations to vcode + refactor ([a30d347](https://github.com/informatievlaanderen/association-registry/commit/a30d3474e21f5059b789b2b1c85992d2c8ffb953))
* or-1338 improve vCode ([2cf40b1](https://github.com/informatievlaanderen/association-registry/commit/2cf40b17c71a2c1678176707e9845e4fbc70c09c))
* OR-1338 make tests fail ([949f212](https://github.com/informatievlaanderen/association-registry/commit/949f212d91e60914c27a56e9c924fd4c1a8a111d))
* or-1338 make vcode futureproof ([10f8512](https://github.com/informatievlaanderen/association-registry/commit/10f8512dd62356f7e59c7689fbb456e3d0318e1d))

# [1.72.0](https://github.com/informatievlaanderen/association-registry/compare/v1.71.0...v1.72.0) (2022-11-29)


### Features

* or-1301 update uri for public api ([52a1265](https://github.com/informatievlaanderen/association-registry/commit/52a126594f482870dce9099b54545e861ac2c031))

# [1.71.0](https://github.com/informatievlaanderen/association-registry/compare/v1.70.0...v1.71.0) (2022-11-16)


### Features

* or-1267 use tryparseexact instead of try-catch for dateonly convertors ([b1437cd](https://github.com/informatievlaanderen/association-registry/commit/b1437cd0c01727b10098633ccf4ffbecc877d511))
* or-1303 add tests for facets, fixed some bugs ([31949ac](https://github.com/informatievlaanderen/association-registry/commit/31949ac4c2aa130158962290b05d76d53e556bbd))

# [1.70.0](https://github.com/informatievlaanderen/association-registry/compare/v1.69.0...v1.70.0) (2022-11-16)


### Features

* or-1267 add custom validation message for kbonummer too short ([5b97398](https://github.com/informatievlaanderen/association-registry/commit/5b9739814c30575abdb85d391bf680998f667486))
* or-1267 add nice validation message for invalid date format ([dd80745](https://github.com/informatievlaanderen/association-registry/commit/dd807458cc9afbea18cc46612a58ae0e50a4cfbb))
* or-1303 add query to hoofdactiviteiten facets ([4dbf820](https://github.com/informatievlaanderen/association-registry/commit/4dbf820ee96439a9fe7c7ed2faf56720524a0a24))

# [1.69.0](https://github.com/informatievlaanderen/association-registry/compare/v1.68.0...v1.69.0) (2022-11-15)


### Features

* or-1280 refactor: move stuff to domain project ([8ffa35a](https://github.com/informatievlaanderen/association-registry/commit/8ffa35ad7c5fc109b2e47cf62cfc608852a2ba5d))

# [1.68.0](https://github.com/informatievlaanderen/association-registry/compare/v1.67.0...v1.68.0) (2022-11-15)


### Features

* or-1280 cleanup test project ([69b810b](https://github.com/informatievlaanderen/association-registry/commit/69b810bade9cf79d49953295c906d4e2d0e9c7c2))
* or-1280 first try ([6c9f502](https://github.com/informatievlaanderen/association-registry/commit/6c9f5028f50dfd9e431a00f29594c40161cbc33d))
* or-1280 fix tests ([4be691b](https://github.com/informatievlaanderen/association-registry/commit/4be691b9d4b2e5fca8bf4233c821f81001046738))
* or-1280 make exceptions serializable ([382488a](https://github.com/informatievlaanderen/association-registry/commit/382488a93dfccbd9be47dce7e36eaf2108d2d00a))
* or-1280 remove obsolete DomainException ([9773eeb](https://github.com/informatievlaanderen/association-registry/commit/9773eeb2b54635d6e71a38d51316b232d5ead2ba))
* or-1280 return 400 on invalid kbo nummer ([cd03352](https://github.com/informatievlaanderen/association-registry/commit/cd03352a8a58169736052e770afe365e73b81cf3))
* or-1280 return 400 on invalid startdatum ([febbb5b](https://github.com/informatievlaanderen/association-registry/commit/febbb5baa58aa6a200362f1e96c842300df42cd0))

# [1.67.0](https://github.com/informatievlaanderen/association-registry/compare/v1.66.0...v1.67.0) (2022-11-15)


### Features

* or-1303 cleanup ([4710ae3](https://github.com/informatievlaanderen/association-registry/commit/4710ae3d223f432ce564862dae2a11d62bcdb361))
* or-1303 modify hoofdactiviteitfacets so code and naam is returned instead of naam only ([5172675](https://github.com/informatievlaanderen/association-registry/commit/51726758a18d6a9a625a2198004422e37c179fbf))
* or-1303 remove brolfeederhoofdactiviteit, move hoofdactiviteit to common project ([b545d41](https://github.com/informatievlaanderen/association-registry/commit/b545d415d582822140b88f751ea44b710bd32da0))

# [1.66.0](https://github.com/informatievlaanderen/association-registry/compare/v1.65.0...v1.66.0) (2022-11-14)


### Features

* or-1267 datumlaatsteaanpassing in metadata voor vereniging detail ([e36e773](https://github.com/informatievlaanderen/association-registry/commit/e36e77311d110cf0e670251e353affb883911682))

# [1.65.0](https://github.com/informatievlaanderen/association-registry/compare/v1.64.0...v1.65.0) (2022-11-10)


### Features

* or-1267 add test for mod97 ([2f3c59e](https://github.com/informatievlaanderen/association-registry/commit/2f3c59e8b0339804b9585fe0802eac213670574c))

# [1.64.0](https://github.com/informatievlaanderen/association-registry/compare/v1.63.0...v1.64.0) (2022-11-10)


### Features

* or-1267 add some forgotten exceptions ([3b42334](https://github.com/informatievlaanderen/association-registry/commit/3b42334950a332f50c3bc06d506c9c77e8fe57fe))
* or-1267 extra validatie, oa mod97 ([482d9e2](https://github.com/informatievlaanderen/association-registry/commit/482d9e21f76c6da0b8a5df774efc1bd85f9b51af))

# [1.63.0](https://github.com/informatievlaanderen/association-registry/compare/v1.62.0...v1.63.0) (2022-11-09)


### Features

* or-1267 add fields to registreer vereniging ([4bdd708](https://github.com/informatievlaanderen/association-registry/commit/4bdd70819ca33e4cb2266a3d8c207851618934e8))
* or-1267 cleanup vereniging state ([e90e6a1](https://github.com/informatievlaanderen/association-registry/commit/e90e6a19cf07d306e6b9f188a92cb35fde1e6288))
* or-1267 cover extra validation ([a141891](https://github.com/informatievlaanderen/association-registry/commit/a141891a21a1b15d93564febda55c435cd909018))
* or-1267 extra fields registreer vereniging: write-side (WIP) ([2f27b3e](https://github.com/informatievlaanderen/association-registry/commit/2f27b3e9a239b693ec5ff3330171dbd96256e8c3))

# [1.62.0](https://github.com/informatievlaanderen/association-registry/compare/v1.61.0...v1.62.0) (2022-11-08)


### Features

* or-1277 use BaseUrl appsetting instead of AssociationRegistryUrl ([505b915](https://github.com/informatievlaanderen/association-registry/commit/505b91554baf8bb1e38ac89916cfe040578e9d92))

# [1.61.0](https://github.com/informatievlaanderen/association-registry/compare/v1.60.0...v1.61.0) (2022-11-08)


### Features

* or-1277 add link in search verenigingen response to vereniging detail ([b1360ea](https://github.com/informatievlaanderen/association-registry/commit/b1360ea5d2c78e2cd2b2ce8e0219030c849726d8))

# [1.60.0](https://github.com/informatievlaanderen/association-registry/compare/v1.59.0...v1.60.0) (2022-11-07)


### Features

* or-1271 add code to hoofdactiviteit ([533f20b](https://github.com/informatievlaanderen/association-registry/commit/533f20b037fe903809c87bab407994175420407a))

# [1.59.0](https://github.com/informatievlaanderen/association-registry/compare/v1.58.0...v1.59.0) (2022-11-07)


### Features

* or-1245 add vereniging detail projection + endpoint ([02bcfd0](https://github.com/informatievlaanderen/association-registry/commit/02bcfd000fe881e3ad424eeb06e019fdc06d3ae0))
* or-1245 add verenigingen detail with actual data ([4ea361c](https://github.com/informatievlaanderen/association-registry/commit/4ea361c70afd17ddd792f5e0136cb55761bc9ea2))

# [1.58.0](https://github.com/informatievlaanderen/association-registry/compare/v1.57.0...v1.58.0) (2022-11-04)


### Features

* or-1293 update beheer and acm swagger docs ([108b32a](https://github.com/informatievlaanderen/association-registry/commit/108b32a865bc951ad355f05c8231effc08f13942))
* or-1295 add swagger example validationProblemDetail ([704c85a](https://github.com/informatievlaanderen/association-registry/commit/704c85af88e91ee6166a7481743967e57c422f9b))

# [1.57.0](https://github.com/informatievlaanderen/association-registry/compare/v1.56.0...v1.57.0) (2022-11-04)


### Features

* or-1295 add tests for validation ([56865e6](https://github.com/informatievlaanderen/association-registry/commit/56865e62768581e0780f0a7ca6a9120d7c4609ea))

# [1.56.0](https://github.com/informatievlaanderen/association-registry/compare/v1.55.1...v1.56.0) (2022-11-04)


### Features

* or-1295 throw validationException when modelstate is invalid ([765002e](https://github.com/informatievlaanderen/association-registry/commit/765002e90f5ed5a14b9730f6b24a67d13c287f9c))

## [1.55.1](https://github.com/informatievlaanderen/association-registry/compare/v1.55.0...v1.55.1) (2022-11-03)


### Bug Fixes

* or-1293 fix uri in docs ([8453e7d](https://github.com/informatievlaanderen/association-registry/commit/8453e7dde9240ff0f04ed28b695a0945bd8d63b9))

# [1.55.0](https://github.com/informatievlaanderen/association-registry/compare/v1.54.0...v1.55.0) (2022-11-02)


### Features

* or-1265 add dotcover to build.sh ([59ac443](https://github.com/informatievlaanderen/association-registry/commit/59ac4439676796aaffb7e36a1146cff9375c5b20))

# [1.54.0](https://github.com/informatievlaanderen/association-registry/compare/v1.53.0...v1.54.0) (2022-11-02)


### Features

* or-1268 use fluent mapping for elastic ([6227ee0](https://github.com/informatievlaanderen/association-registry/commit/6227ee01b3bcfb0a76aacc040f9e94a9762d59e9))

# [1.53.0](https://github.com/informatievlaanderen/association-registry/compare/v1.52.0...v1.53.0) (2022-10-31)


### Bug Fixes

* or-1293 adjust namespaces ([36cdde5](https://github.com/informatievlaanderen/association-registry/commit/36cdde5dd246f9a651681836cd964d403e8edefd))
* or-1293 move fix to base class ([848184e](https://github.com/informatievlaanderen/association-registry/commit/848184e188b999c7df0556f8b0e141f0bdd4749f))
* or-1293 try manually setting DisplayNameResolver ([062a3fc](https://github.com/informatievlaanderen/association-registry/commit/062a3fcf952c6bb76043b29a5bf2b44dab712a99))
* or-1293 use validator test class on inner classes ([0c4d217](https://github.com/informatievlaanderen/association-registry/commit/0c4d21783dde12bcd04c1e06127e9b4abe7f15e1))


### Features

* or-1293 update swagger docs ([88d2aa3](https://github.com/informatievlaanderen/association-registry/commit/88d2aa31772ed074fa1d94a4bf27c88dad5cc3d3))

# [1.52.0](https://github.com/informatievlaanderen/association-registry/compare/v1.51.1...v1.52.0) (2022-10-31)


### Features

* or-1273 move facets to specific object ([4d89787](https://github.com/informatievlaanderen/association-registry/commit/4d897878c85d08c2a235d69af04f32294b97d171))

## [1.51.1](https://github.com/informatievlaanderen/association-registry/compare/v1.51.0...v1.51.1) (2022-10-28)


### Bug Fixes

* or-1279 clean up ([5ac6c9c](https://github.com/informatievlaanderen/association-registry/commit/5ac6c9ce56d7bff811b9b1488cad64321167b6dd))

# [1.51.0](https://github.com/informatievlaanderen/association-registry/compare/v1.50.0...v1.51.0) (2022-10-28)


### Features

* or-1270 extra logging ([d7f8aff](https://github.com/informatievlaanderen/association-registry/commit/d7f8aff117773b9bae24020d44fc0ce6e5f0d609))
* or-1270 fix wait for ([e752b58](https://github.com/informatievlaanderen/association-registry/commit/e752b580e1fbe51237100e1dc0dc63fb512fd638))
* or-1270 refactor 2.0 ([472fc87](https://github.com/informatievlaanderen/association-registry/commit/472fc876d608635b721b2c4c85cf59a6635a1b83))
* or-1270 wait for elastic to become available ([ef0201c](https://github.com/informatievlaanderen/association-registry/commit/ef0201cf78e76895033bf61cea7d110f4b7a0fe4))

# [1.50.0](https://github.com/informatievlaanderen/association-registry/compare/v1.49.0...v1.50.0) (2022-10-27)


### Features

* or-1244 throw exception when naam is null or empty ([11fc059](https://github.com/informatievlaanderen/association-registry/commit/11fc0591db3287f1155e737c873cb75647e09ff5))

# [1.49.0](https://github.com/informatievlaanderen/association-registry/compare/v1.48.0...v1.49.0) (2022-10-27)


### Features

* or-1244 make event mediator async ([9dd59ac](https://github.com/informatievlaanderen/association-registry/commit/9dd59ac8954cc40ec823fc8e8c2415082ed59f8f))

# [1.48.0](https://github.com/informatievlaanderen/association-registry/compare/v1.47.0...v1.48.0) (2022-10-26)


### Features

* or-1274 remove adressvoorstelling + make hoofdlocatie of type locatie ([6cbe68f](https://github.com/informatievlaanderen/association-registry/commit/6cbe68f984631729068d40c5b99bd8351e92c42c))

# [1.47.0](https://github.com/informatievlaanderen/association-registry/compare/v1.46.3...v1.47.0) (2022-10-25)


### Features

* or-1274 add locatie object to projection ([fc1fc94](https://github.com/informatievlaanderen/association-registry/commit/fc1fc9437de8caceb2fb44fd554f2cadab700f5f))

## [1.46.3](https://github.com/informatievlaanderen/association-registry/compare/v1.46.2...v1.46.3) (2022-10-25)

## [1.46.2](https://github.com/informatievlaanderen/association-registry/compare/v1.46.1...v1.46.2) (2022-10-25)

## [1.46.1](https://github.com/informatievlaanderen/association-registry/compare/v1.46.0...v1.46.1) (2022-10-25)

# [1.46.0](https://github.com/informatievlaanderen/association-registry/compare/v1.45.0...v1.46.0) (2022-10-24)


### Features

* or-1244 use options in startup - public API ([b686b84](https://github.com/informatievlaanderen/association-registry/commit/b686b843a8b08b21a4afadffbc36329d3477de77))
* remove connectionstring from config ([d6b4ba8](https://github.com/informatievlaanderen/association-registry/commit/d6b4ba8c98be6c2243e44df94ed08777926f5186))

# [1.45.0](https://github.com/informatievlaanderen/association-registry/compare/v1.44.0...v1.45.0) (2022-10-24)


### Features

* or-1244 add correct xml comments ([2cee54e](https://github.com/informatievlaanderen/association-registry/commit/2cee54e21e787eb4fc4ceb975518a158f414bb1b))
* or-1244 add documentation ([a2600a2](https://github.com/informatievlaanderen/association-registry/commit/a2600a253931477f6518d1650722a5ad10ac5317))
* or-1244 add facets - Does not yet work ([20c9329](https://github.com/informatievlaanderen/association-registry/commit/20c932915fce56569b5ea8cca48f2c077f552cfe))
* or-1244 don't use automapping for now ([665c656](https://github.com/informatievlaanderen/association-registry/commit/665c6563350b6eee83d077b9a114a13ec7043a2b))
* or-1244 make exceptions constructor public ([44ad49f](https://github.com/informatievlaanderen/association-registry/commit/44ad49f15b74714dc132575dd75fd2efe14ff814))
* or-1244 make exceptions serializable ([068ea40](https://github.com/informatievlaanderen/association-registry/commit/068ea40a47c2b4c84aa78c2798df591296b530b0))
* or-1244 make exceptions serializable ([eee2c0d](https://github.com/informatievlaanderen/association-registry/commit/eee2c0dbbe69863e5b4e4d66600d70058a2c9852))
* or-1244 provide moar randomness ([04897d8](https://github.com/informatievlaanderen/association-registry/commit/04897d8af64d8bac70ef64ee07384d391eb1451b))
* or-1244 rename Id to VCode in API search response ([2bc6b85](https://github.com/informatievlaanderen/association-registry/commit/2bc6b85a9a64f0d028f1f8c860119f2d2e59962c))
* or-1244 use class io record so we can add xml docs ([85844c0](https://github.com/informatievlaanderen/association-registry/commit/85844c0fe3c1c78aa39a8e33f6458d2476f65c8d))
* or-1244 WIP pagination (untested) ([a41a245](https://github.com/informatievlaanderen/association-registry/commit/a41a24511406caae8c6c59cd115e997c2559f87c))

# [1.44.0](https://github.com/informatievlaanderen/association-registry/compare/v1.43.0...v1.44.0) (2022-10-19)


### Features

* or-1244 create repository for elastic (testablity) ([a347b2f](https://github.com/informatievlaanderen/association-registry/commit/a347b2f5b1678af492c176cb70dc5c3fd57fca8e))
* or-1244 rename repo.save -> repo.index + async ([bda4c98](https://github.com/informatievlaanderen/association-registry/commit/bda4c98ceeca320e3d297119ede7ba633473400b))

# [1.43.0](https://github.com/informatievlaanderen/association-registry/compare/v1.42.0...v1.43.0) (2022-10-19)


### Features

* or-1244 expand brolfeeder with locaties and activiteiten ([170d756](https://github.com/informatievlaanderen/association-registry/commit/170d756f4f05514d6446b0ed202dc3e53c6c8080))
* or-1244 expose new ES fields through API ([21ec93b](https://github.com/informatievlaanderen/association-registry/commit/21ec93bdacfe1d91fb75dd8df00eeb478032da78))
* or-1244 refactor VCode tests ([9698a1b](https://github.com/informatievlaanderen/association-registry/commit/9698a1ba7f18667cfd6d2b5e9ff804bd6f68404a))

# [1.42.0](https://github.com/informatievlaanderen/association-registry/compare/v1.41.1...v1.42.0) (2022-10-18)


### Features

* or-1244 add brolFeeder ([014f0ac](https://github.com/informatievlaanderen/association-registry/commit/014f0aca3c0b142a03ca0e0bada33440a0824bc9))
* or-1244 add dummy data for projections ([c2b05d2](https://github.com/informatievlaanderen/association-registry/commit/c2b05d2d5430c9d933536e4fb1ee6dd0387786ed))
* or-1244 add VCode as value object ([077f629](https://github.com/informatievlaanderen/association-registry/commit/077f6295f555e424b9373a933f0344251e11e0c1))

## [1.41.1](https://github.com/informatievlaanderen/association-registry/compare/v1.41.0...v1.41.1) (2022-10-17)

# [1.41.0](https://github.com/informatievlaanderen/association-registry/compare/v1.40.0...v1.41.0) (2022-10-13)


### Features

* or-1201 wire everything up ([f67156d](https://github.com/informatievlaanderen/association-registry/commit/f67156dc1da9046c1d45f28f9691e05677f7c9e4))
* or-1213 configure marten deamon ([0cec9b7](https://github.com/informatievlaanderen/association-registry/commit/0cec9b7427dacdc409ec4ed922979f2e46bf17f8))

# [1.40.0](https://github.com/informatievlaanderen/association-registry/compare/v1.39.0...v1.40.0) (2022-10-13)


### Features

* or-1201 add es to github actions ([aaad251](https://github.com/informatievlaanderen/association-registry/commit/aaad2513af8b158b7a88a051d0c55a60bffeab62))
* or-1201 allow search on elasticsearch index ([cd703b0](https://github.com/informatievlaanderen/association-registry/commit/cd703b0008ebfcba67a13bf89bf57e713cf1f5fc))
* or-1201 clean up ([8a34106](https://github.com/informatievlaanderen/association-registry/commit/8a34106410e4252274e69e79709e2b1894673d24))
* or-1201 map elasticsearch to search verenigingen response ([d44a04a](https://github.com/informatievlaanderen/association-registry/commit/d44a04a82d695e34459c15bd3caaa25e8bd018f8))
* or-1201 more cleanup ([cf7f3ff](https://github.com/informatievlaanderen/association-registry/commit/cf7f3ff520f1c9d93294ef93cae872e2ad8a20bc))
* or-1201 use env ([6c19b09](https://github.com/informatievlaanderen/association-registry/commit/6c19b092217e732cdb4417e339a48a8769bef50c))

# [1.39.0](https://github.com/informatievlaanderen/association-registry/compare/v1.38.0...v1.39.0) (2022-10-13)


### Features

* or-1213 add eventstore, repository and commandhandler ([a07da03](https://github.com/informatievlaanderen/association-registry/commit/a07da0393af3bcb5a51b873de25a8fbd071d0d86))
* or-1213 apply review comments ([0f71a8e](https://github.com/informatievlaanderen/association-registry/commit/0f71a8e82d87744acbbf64f196ef71f0d4ac7830))
* or-1213 cleanup ([bfcd5e0](https://github.com/informatievlaanderen/association-registry/commit/bfcd5e0fdcea70041c3201eaf391d7c2c2769edb))
* or-1213 cleanup + try fix unittest ([9e97d68](https://github.com/informatievlaanderen/association-registry/commit/9e97d68dbb16b48d4ac789ebf702721f6011a890))
* or-1213 create API endpoint for create verenigingen ([7c84363](https://github.com/informatievlaanderen/association-registry/commit/7c843635f79768f3fb3f4d67eba3ec37edecbfd7))
* or-1213 create api project, add postgress db to docker compose ([812fbc2](https://github.com/informatievlaanderen/association-registry/commit/812fbc21a463c188457e9f44991616c465e56714))
* or-1213 implement waitFor ([9d74f30](https://github.com/informatievlaanderen/association-registry/commit/9d74f30c9ce3676717f12a65ed384259a16db0dd))
* or-1213 implement waitFor amendum ([d7139c8](https://github.com/informatievlaanderen/association-registry/commit/d7139c89bbafca1595a15d53cede6dfcc786ff12))
* or-1213 limit number of tries for WaitFor ([239c26f](https://github.com/informatievlaanderen/association-registry/commit/239c26f8af4882dea975ff109b314182894c2e55))
* or-1213 refactor tests ([9a41eaf](https://github.com/informatievlaanderen/association-registry/commit/9a41eaf13ac70d5bbefa90bf2eeb36d5fdeb46fd))
* or-1213 try fix hanging tests ([7038473](https://github.com/informatievlaanderen/association-registry/commit/70384731c3fb9c1d47bf77532196242ac4d97838))

# [1.38.0](https://github.com/informatievlaanderen/association-registry/compare/v1.37.0...v1.38.0) (2022-10-07)


### Features

* OR-1234 use workspace env var ([#51](https://github.com/informatievlaanderen/association-registry/issues/51)) ([705ec56](https://github.com/informatievlaanderen/association-registry/commit/705ec56cfab6dca7e7b1aac4c1be0bcc2f91d5ac))

# [1.37.0](https://github.com/informatievlaanderen/association-registry/compare/v1.36.0...v1.37.0) (2022-10-07)


### Features

* or-1234 enable identityserver fake image for VR ([fec8eeb](https://github.com/informatievlaanderen/association-registry/commit/fec8eebf1c15d05dcf10df0b03de984371d77737))
* or-1234 rollback github_workspace ([bfc85c2](https://github.com/informatievlaanderen/association-registry/commit/bfc85c218effbada08328f00ba048aca893e558a))
* or-1234 try with ([222fe01](https://github.com/informatievlaanderen/association-registry/commit/222fe015841d9804c5c022f7e5bc2e1d362f36d9))

# [1.36.0](https://github.com/informatievlaanderen/association-registry/compare/v1.35.0...v1.36.0) (2022-10-04)


### Features

* or-1237 allow short rrns ([1b073ca](https://github.com/informatievlaanderen/association-registry/commit/1b073ca50baa5b1726b1237ea346d58563a7899e))
* or-1237 allow sort rrns in request ([277830f](https://github.com/informatievlaanderen/association-registry/commit/277830f5a315cd92995ab97a6f7390a2ce56d763))

# [1.35.0](https://github.com/informatievlaanderen/association-registry/compare/v1.34.0...v1.35.0) (2022-09-30)


### Features

* OR-1229 update base uri ([23f2883](https://github.com/informatievlaanderen/association-registry/commit/23f28837c1d05ed8d9b4a9b01e49cef0d267d18b))

# [1.34.0](https://github.com/informatievlaanderen/association-registry/compare/v1.33.0...v1.34.0) (2022-09-30)


### Features

* or-1224 fix swagger documentation for dateonly ([30e5fb9](https://github.com/informatievlaanderen/association-registry/commit/30e5fb9e630483092ca6c4f0db7f5815f698b2be))

# [1.33.0](https://github.com/informatievlaanderen/association-registry/compare/v1.32.0...v1.33.0) (2022-09-29)


### Features

* rename search to zoeken ([f3e397d](https://github.com/informatievlaanderen/association-registry/commit/f3e397ddccc10c4ecee86897fed8f0a299134493))

# [1.32.0](https://github.com/informatievlaanderen/association-registry/compare/v1.31.0...v1.32.0) (2022-09-29)


### Features

* or-1234 clean up ([a64d959](https://github.com/informatievlaanderen/association-registry/commit/a64d9590ee979c60b3223fda7144ba9993468676))
* or-1234 make identity server image generic ([cdde91c](https://github.com/informatievlaanderen/association-registry/commit/cdde91cfc1bdc23464ea092c6fe8899339388b81))

# [1.31.0](https://github.com/informatievlaanderen/association-registry/compare/v1.30.0...v1.31.0) (2022-09-29)


### Features

* or-1177 add security policy to ACM API ([65290b5](https://github.com/informatievlaanderen/association-registry/commit/65290b57447caafa5f2ced462b80e355389641a7))
* or-1177 skip security tests until we have an identity server image that we can use in the CI for VR ([bb48a87](https://github.com/informatievlaanderen/association-registry/commit/bb48a876550708945a7fe50c8908bfb563ca52fb))

# [1.30.0](https://github.com/informatievlaanderen/association-registry/compare/v1.29.0...v1.30.0) (2022-09-28)


### Features

* or-1230 fix urls of activiteiten ([5552c75](https://github.com/informatievlaanderen/association-registry/commit/5552c7545d158f9207c1bc999fca00a12acc0645))

# [1.29.0](https://github.com/informatievlaanderen/association-registry/compare/v1.28.0...v1.29.0) (2022-09-28)


### Features

* OR-1230 add meaningfull examples ([b76892c](https://github.com/informatievlaanderen/association-registry/commit/b76892c41bb094e01d14a330698e8c950710e5a4))

# [1.28.0](https://github.com/informatievlaanderen/association-registry/compare/v1.27.0...v1.28.0) (2022-09-28)


### Features

* OR-1229 replace json-ld contexts with Uri ([b62baf5](https://github.com/informatievlaanderen/association-registry/commit/b62baf547e29f1416958dc22597b03ee7659936e))

# [1.27.0](https://github.com/informatievlaanderen/association-registry/compare/v1.26.0...v1.27.0) (2022-09-27)


### Features

* or-1209 expose json-ld context files ([fa3107a](https://github.com/informatievlaanderen/association-registry/commit/fa3107a46730f0b3212661a6b89fecbc34cadaf4))

# [1.26.0](https://github.com/informatievlaanderen/association-registry/compare/v1.25.0...v1.26.0) (2022-09-27)


### Features

* or-1224 also apply dateonly convertor in examples ([3496b86](https://github.com/informatievlaanderen/association-registry/commit/3496b862fef515ce8690616d444de9467bad668c))
* or-1224 cleanup ([7bf39d7](https://github.com/informatievlaanderen/association-registry/commit/7bf39d7843d7540b4446f6496b7695faafcad227))
* or-1224 moar cleanup ([93c0f87](https://github.com/informatievlaanderen/association-registry/commit/93c0f875744e5a2d08820f92e7bf59566d66e3bd))

# [1.25.0](https://github.com/informatievlaanderen/association-registry/compare/v1.24.1...v1.25.0) (2022-09-26)


### Features

* or-1220 add beheerder to activity ([7c5157e](https://github.com/informatievlaanderen/association-registry/commit/7c5157e8b804153482ba9b82d27be0ad7a590366))

## [1.24.1](https://github.com/informatievlaanderen/association-registry/compare/v1.24.0...v1.24.1) (2022-09-26)


### Bug Fixes

* fix build ([e51bcfb](https://github.com/informatievlaanderen/association-registry/commit/e51bcfbba6734ebb903fd6e9278521bdd1add2bb))

# [1.24.0](https://github.com/informatievlaanderen/association-registry/compare/v1.23.0...v1.24.0) (2022-09-26)


### Features

* or-1221 add laatstgewijzigd date to vereningdetail ([46a6083](https://github.com/informatievlaanderen/association-registry/commit/46a60838027e76c084bab0fda486cbe9ed8b2291))

# [1.23.0](https://github.com/informatievlaanderen/association-registry/compare/v1.22.1...v1.23.0) (2022-09-26)


### Features

* or-1224 format start and end dates ([bc5af3a](https://github.com/informatievlaanderen/association-registry/commit/bc5af3a4a20616fcff3f076fb7d0321aa9143755))

## [1.22.1](https://github.com/informatievlaanderen/association-registry/compare/v1.22.0...v1.22.1) (2022-09-20)


### Bug Fixes

* OR-1210 fix staging push images ([392af58](https://github.com/informatievlaanderen/association-registry/commit/392af58e3b6ed5596ca4a3bce2f12418092f0a42))

# [1.22.0](https://github.com/informatievlaanderen/association-registry/compare/v1.21.0...v1.22.0) (2022-09-20)


### Features

* or-1210 fix build version ([6873168](https://github.com/informatievlaanderen/association-registry/commit/6873168c64391b487647ace0ff0fbdb7736e1041))

# [1.21.0](https://github.com/informatievlaanderen/association-registry/compare/v1.20.2...v1.21.0) (2022-09-20)


### Features

* or-1210 add build dependency ([115f88c](https://github.com/informatievlaanderen/association-registry/commit/115f88c6aa6e59ee951dd3e475790d28aaba77b8))

## [1.20.2](https://github.com/informatievlaanderen/association-registry/compare/v1.20.1...v1.20.2) (2022-09-20)


### Bug Fixes

* OR-1210 parse repo name ([cda5a23](https://github.com/informatievlaanderen/association-registry/commit/cda5a235f32ebf8d5597e1d2bbfeafaa9e7869b4))

## [1.20.1](https://github.com/informatievlaanderen/association-registry/compare/v1.20.0...v1.20.1) (2022-09-20)


### Bug Fixes

* OR-1210 install python deps ([75800ed](https://github.com/informatievlaanderen/association-registry/commit/75800ed32adc38912ff197e36e65a5b300a6dfb7))

# [1.20.0](https://github.com/informatievlaanderen/association-registry/compare/v1.19.0...v1.20.0) (2022-09-19)


### Features

* or-1210 add cache python ([0d93e18](https://github.com/informatievlaanderen/association-registry/commit/0d93e1807828f1f75e0da3906960ffea0d1a9f63))

# [1.19.0](https://github.com/informatievlaanderen/association-registry/compare/v1.18.0...v1.19.0) (2022-09-19)


### Features

* or-1210 add python + use needs ([773e400](https://github.com/informatievlaanderen/association-registry/commit/773e400bdd22d6ce6626df2958c29d6fa11d5f93))

# [1.18.0](https://github.com/informatievlaanderen/association-registry/compare/v1.17.0...v1.18.0) (2022-09-19)


### Features

* or-1210 fix cache paket for atlassian ([3106eef](https://github.com/informatievlaanderen/association-registry/commit/3106eef244d74dc9c077654832815f2645b932e7))

# [1.17.0](https://github.com/informatievlaanderen/association-registry/compare/v1.16.0...v1.17.0) (2022-09-19)


### Features

* or-1210 fix download path of artifact ([96f039b](https://github.com/informatievlaanderen/association-registry/commit/96f039b71480e4521f06a946413facc2bd5757d9))

# [1.16.0](https://github.com/informatievlaanderen/association-registry/compare/v1.15.0...v1.16.0) (2022-09-19)


### Features

* or-1210 modify docker image names ([b24fb10](https://github.com/informatievlaanderen/association-registry/commit/b24fb109787524a62791e9414116dc7a61d6ed96))

# [1.15.0](https://github.com/informatievlaanderen/association-registry/compare/v1.14.1...v1.15.0) (2022-09-19)


### Features

* or-1210 split build with artifacts ([25f2893](https://github.com/informatievlaanderen/association-registry/commit/25f2893e1735672efd15c7ef53a3ea5d606a622c))

## [1.14.1](https://github.com/informatievlaanderen/association-registry/compare/v1.14.0...v1.14.1) (2022-09-19)


### Bug Fixes

* OR-1181 modified awscurl polling action path in github workflows ([e970e97](https://github.com/informatievlaanderen/association-registry/commit/e970e97208db50f3fa88ec4720130ef6d91f2a17))

# [1.14.0](https://github.com/informatievlaanderen/association-registry/compare/v1.13.0...v1.14.0) (2022-09-19)


### Features

* import resharpersettings from OR ([31cda81](https://github.com/informatievlaanderen/association-registry/commit/31cda81514f68f4bdd6545706ee20aced9456a0e))

# [1.13.0](https://github.com/informatievlaanderen/association-registry/compare/v1.12.0...v1.13.0) (2022-09-15)


### Features

* or-1181 add detail vereniging ([f091615](https://github.com/informatievlaanderen/association-registry/commit/f09161517961455a9bbb8ff81737abd0c60dc3f8))

# [1.12.0](https://github.com/informatievlaanderen/association-registry/compare/v1.11.0...v1.12.0) (2022-09-09)


### Features

* or-1182 add xml comments ([abe42ff](https://github.com/informatievlaanderen/association-registry/commit/abe42ff7d16c92906cefd8ea5acee5a1ff3bdf85))

# [1.11.0](https://github.com/informatievlaanderen/association-registry/compare/v1.10.0...v1.11.0) (2022-09-08)


### Bug Fixes

* OR-1182 add default bucket ([56674ee](https://github.com/informatievlaanderen/association-registry/commit/56674ee3654ad7a118a6f356f4563bf895018e5c))
* OR-1182 add default bucket to pre merge tests ([52eab89](https://github.com/informatievlaanderen/association-registry/commit/52eab898df402b99c1d89880ddc193976ca5b239))
* OR-1182 add minio to pre-merge tests workflow ([7af2f21](https://github.com/informatievlaanderen/association-registry/commit/7af2f21ef9ef1209e5cbfd6a3e882cd0ca22fc9a))
* OR-1182 seed minio with json ld context blob ([ae0fb53](https://github.com/informatievlaanderen/association-registry/commit/ae0fb536a2021408eab8d6192555e689c9d8d280))


### Features

* OR-1182 add json-ld context to ListVerenigingen ([a9220f6](https://github.com/informatievlaanderen/association-registry/commit/a9220f645280af2a2e1fed37bd8b5d9248c06e50))

# [1.10.0](https://github.com/informatievlaanderen/association-registry/compare/v1.9.0...v1.10.0) (2022-09-07)


### Features

* or-1182 implement verenigingen controller + éfirst integration tests ([c31052d](https://github.com/informatievlaanderen/association-registry/commit/c31052dd7e0e296325e2fca22edc76613711edd0))
* or-1182 optimisation of resources in tests ([895736d](https://github.com/informatievlaanderen/association-registry/commit/895736d889bcadfa18b723026ae41e809a7e3097))

# [1.9.0](https://github.com/informatievlaanderen/association-registry/compare/v1.8.0...v1.9.0) (2022-08-31)


### Features

* or-1158 add get all enpoint + add put data endpoint ([2ea586a](https://github.com/informatievlaanderen/association-registry/commit/2ea586ab512a431137997f5fa37aab78c4a31440))

# [1.8.0](https://github.com/informatievlaanderen/association-registry/compare/v1.7.0...v1.8.0) (2022-08-30)


### Features

* or-1158 fix ([0405576](https://github.com/informatievlaanderen/association-registry/commit/040557622cc4cc9949106bb604de629ce1c38a44))
* or-1158 move startup and program to root ([aa414b4](https://github.com/informatievlaanderen/association-registry/commit/aa414b4077bdef52788a6fec6dd93d93e2f8d5c0))

# [1.7.0](https://github.com/informatievlaanderen/association-registry/compare/v1.6.1...v1.7.0) (2022-08-30)


### Features

* or-1175 add manual deploy workflow ([30ed93d](https://github.com/informatievlaanderen/association-registry/commit/30ed93ded8d8ef5cc1549e4c45768a5da6e26132))

## [1.6.1](https://github.com/informatievlaanderen/association-registry/compare/v1.6.0...v1.6.1) (2022-08-29)


### Bug Fixes

* or-1175 check if blob exists before trying to delete ([9c025b6](https://github.com/informatievlaanderen/association-registry/commit/9c025b6dfa4d1fabde7ee9d3693a502303858f0a))

# [1.6.0](https://github.com/informatievlaanderen/association-registry/compare/v1.5.1...v1.6.0) (2022-08-29)


### Features

* or-1175 log s3 bucket and blob name ([ab6e01d](https://github.com/informatievlaanderen/association-registry/commit/ab6e01de2ab9e6b54aaae3a95865a90b5d48ef78))

## [1.5.1](https://github.com/informatievlaanderen/association-registry/compare/v1.5.0...v1.5.1) (2022-08-26)


### Bug Fixes

* or-1175 remove unused code ([02929f4](https://github.com/informatievlaanderen/association-registry/commit/02929f466534db8ddd00a57ac9454e75f9c5bfd6))

# [1.5.0](https://github.com/informatievlaanderen/association-registry/compare/v1.4.6...v1.5.0) (2022-08-26)


### Features

* or-1175 allow minio to be empty on startup + use S3 ([65249a7](https://github.com/informatievlaanderen/association-registry/commit/65249a7c10f48c861efd882e3ed4c0806790edab))
* or-1175 integratie met s3 ([eaecac7](https://github.com/informatievlaanderen/association-registry/commit/eaecac7d68bf7fd8001f1f115f666eea1cfc54d0))
* or-1175 integratie met s3 ([7535985](https://github.com/informatievlaanderen/association-registry/commit/753598556695e1ca6aa62ae1d49ed9adf5646ba3))

## [1.4.6](https://github.com/informatievlaanderen/association-registry/compare/v1.4.5...v1.4.6) (2022-08-24)


### Bug Fixes

* or-1170 change ports of docker app ([e60100f](https://github.com/informatievlaanderen/association-registry/commit/e60100fbba3ff84be1dce237f9ed035d20bb10db))

## [1.4.5](https://github.com/informatievlaanderen/association-registry/compare/v1.4.4...v1.4.5) (2022-08-24)


### Bug Fixes

* or-1170 tag before push ([6248733](https://github.com/informatievlaanderen/association-registry/commit/6248733364cce3af741f63c4022ce9dfd0cc3bd7))

## [1.4.4](https://github.com/informatievlaanderen/association-registry/compare/v1.4.3...v1.4.4) (2022-08-24)


### Bug Fixes

* or-1170 remove unused env var ([bf6debb](https://github.com/informatievlaanderen/association-registry/commit/bf6debb8962c9c6c3021dd29e0d0a4200efa1bd0))

## [1.4.3](https://github.com/informatievlaanderen/association-registry/compare/v1.4.2...v1.4.3) (2022-08-23)


### Bug Fixes

* or-1170 also push to staging ([8d45ee3](https://github.com/informatievlaanderen/association-registry/commit/8d45ee338a8f431696b1c075346eaa891365014c))

## [1.4.2](https://github.com/informatievlaanderen/association-registry/compare/v1.4.1...v1.4.2) (2022-08-23)


### Bug Fixes

* or-1170 rename ([c0b1984](https://github.com/informatievlaanderen/association-registry/commit/c0b1984374c861ef348b19146c8336c9dbf18000))

## [1.4.1](https://github.com/informatievlaanderen/association-registry/compare/v1.4.0...v1.4.1) (2022-08-23)


### Bug Fixes

* or-1170 use TST registry to tag ([7855da6](https://github.com/informatievlaanderen/association-registry/commit/7855da6c81b531730b9189007183f4b2ca0cc4df))

# [1.4.0](https://github.com/informatievlaanderen/association-registry/compare/v1.3.0...v1.4.0) (2022-08-23)


### Features

* or-1170 push image to TST ([8cb4b67](https://github.com/informatievlaanderen/association-registry/commit/8cb4b67456a6a716a0521482fb9741c4a27b2b3a))

# [1.3.0](https://github.com/informatievlaanderen/association-registry/compare/v1.2.0...v1.3.0) (2022-08-23)


### Features

* or-1170 try updating deps with critical issues ([a0504dc](https://github.com/informatievlaanderen/association-registry/commit/a0504dc9bc2d677c7d11e46d4a107e7c27a78168))

# [1.2.0](https://github.com/informatievlaanderen/association-registry/compare/v1.1.0...v1.2.0) (2022-08-23)


### Features

* or-1170 add dependabot ([afdb6d0](https://github.com/informatievlaanderen/association-registry/commit/afdb6d045680d2826116d8d55726626ce322c6eb))

# [1.1.0](https://github.com/informatievlaanderen/association-registry/compare/v1.0.0...v1.1.0) (2022-08-23)


### Features

* enable jira/confluence releases ([53b0220](https://github.com/informatievlaanderen/association-registry/commit/53b0220505e286ac8c379c55e3c0a17b2f7afedb))

# 1.0.0 (2022-08-23)


### Bug Fixes

* or-1170 fix namespacing and docs ([b0c1f74](https://github.com/informatievlaanderen/association-registry/commit/b0c1f74d37bdf9fa8061b05c0a46786065e47b01))
* or-1170 fix trailing comma ([d12107f](https://github.com/informatievlaanderen/association-registry/commit/d12107fabac030948dcfde65632802b00685307c))
* or-1170 use github token ([b947878](https://github.com/informatievlaanderen/association-registry/commit/b9478780f8bf7184ea09e6cdba7f36c3e2c242b7))


### Features

* or-1130 implement possibility to change verenigingen for a rijksregisternummer ([19763b4](https://github.com/informatievlaanderen/association-registry/commit/19763b45fa7ae02840535d1581293a6e57bea087))
* or-1130 set up acm api ([5280fb4](https://github.com/informatievlaanderen/association-registry/commit/5280fb42a0995776fe6f36566926a54f612dbec9))
* or-1150 add static data ([ea1962c](https://github.com/informatievlaanderen/association-registry/commit/ea1962c4289fe0c1068d63e7fcab014a2c5d0cf4))
* or-1150 handle not found ([11442d2](https://github.com/informatievlaanderen/association-registry/commit/11442d2a2f1152935a85c1bfee09caabdbf90e86))
* or-1170 add ci workflow ([ba6dcb4](https://github.com/informatievlaanderen/association-registry/commit/ba6dcb4ac862d5cb81b56df30ae02d05e8553d1c))
* or-1170 add code owners file ([0559c8e](https://github.com/informatievlaanderen/association-registry/commit/0559c8ea6a8cb3bc894640577ee1f87b85b78def))
* or-1170 add package.json and fix paket.template ([9d8d1aa](https://github.com/informatievlaanderen/association-registry/commit/9d8d1aaeb92c29af7f57b53ea29aeb7c00c89b0d))
