# image_compression — Implementation Roadmap

**Canonical engineering roadmap** · Review baseline: 2026-12-14 · Status: **IN PROGRESS** (static review; runtime NOT ASSESSED)

- Repository: `binesheb/image_compression`
- Product scope, lifecycle, users, supported platforms, data classes and constraints: derive from PRD, README, source and deployment evidence. Unknowns remain NOT ASSESSED.

## Standards baseline (apply proportionately)

- [NIST SSDF SP 800-218 v1.1](https://csrc.nist.gov/pubs/sp/800/218/final) for secure SDLC.
- [OWASP ASVS 5.0.0](https://asvs.owasp.org/), [OWASP Top 10](https://owasp.org/www-project-top-ten/) and [Cheat Sheets](https://cheatsheetseries.owasp.org/) for web/API only; select verification level after threat modelling.
- [CWE](https://cwe.mitre.org/) for weakness classification.
- [SLSA v1.2](https://slsa.dev/spec/v1.2/) and [OpenSSF Scorecard](https://scorecard.dev/) for supply-chain security.
- Applicable [CIS Benchmarks](https://www.cisecurity.org/cis-benchmarks) and vendor hardening guidance for actual platforms.
- Adapt for desktop/mobile/embedded/network/data/library/docs projects; this roadmap is not a certification claim.

## Requirements and architecture

- [ ] Identify authoritative PRD; record PRD NOT PRESENT if absent and decide whether one is needed.
- [ ] Trace requirements to source components, tests and acceptance evidence; reconcile stale/contradictory documents.
- [ ] Document scope, users, data classification, interfaces, dependencies, trust boundaries and threat model.
- [ ] Maintain architecture diagrams and ADRs for material decisions.
- [ ] Link existing plans/security/operations documents; keep this as the canonical implementation roadmap.

## Phases

| Phase | Exit criteria | Status |
|---|---|---|
| P0 Discovery | Inventory PRD, source, tests, dependencies, CI, deployment, documentation | NOT ASSESSED |
| P1 Design | Architecture, threat model, data flows, ADRs and acceptance criteria | NOT ASSESSED |
| P2 Foundation | Reproducible build, config/secrets model, CI and test harness | NOT ASSESSED |
| P3 Delivery | Traceable feature implementation and acceptance tests | NOT ASSESSED |
| P4 Assurance | Security, dependency, static, integration, resilience and recovery tests | NOT ASSESSED |
| P5 Release | Versioning, release notes, SBOM, provenance/signing where feasible, deployment and rollback | NOT ASSESSED |
| P6 Operations | Monitoring, alerting, backup/restore, support and vulnerability response | NOT ASSESSED |

## Security and privacy workstream

- [ ] Threat model assets, entry points, trust boundaries and abuse cases.
- [ ] Verify authentication, authorization, least privilege and tenant/site isolation where applicable.
- [ ] Validate input/output, file handling, injection defenses, rate limits and abuse protections.
- [ ] Scan secrets; protect credentials in source, logs, images, CI and artifacts; define rotation and incident response.
- [ ] Review cryptography, key/certificate lifecycle, data minimization, retention, deletion and auditability.
- [ ] Review dependencies, provenance, licenses, patching, CI permissions, branch protection and workflow pinning.
- [ ] Review container/host/network exposure, service accounts, filesystem permissions and backups where applicable.
- [ ] For device/firmware, assess enrollment, debug interfaces, secure boot, signed OTA and anti-rollback.
- [ ] Record findings with stable ID, severity, confidence, path/line, evidence, impact, standard mapping, remediation, verification and residual risk.

## Quality, release and operations gates

- [ ] Automated unit/integration/end-to-end and negative/authorization tests as relevant.
- [ ] Static analysis, lint/format/type checks, dependency/SCA, license and secret scans.
- [ ] IaC/container/device/configuration scans as applicable.
- [ ] SBOM and artifact integrity/provenance; signing where supported.
- [ ] Performance, compatibility, accessibility and resilience checks as relevant.
- [ ] Migration, backup restore, rollback and disaster-recovery rehearsal for stateful systems.
- [ ] Document installation, configuration, ports/network flows, secrets, data persistence, migrations, health checks, monitoring, backup/restore, upgrades, rollback and support.

## Work register and status rules

Allowed statuses: **NOT ASSESSED, OPEN, PLANNED, IN PROGRESS, BLOCKED, FIXED—UNVERIFIED, VERIFIED, ACCEPTED RISK**. VERIFIED requires implementation evidence, test result, reviewer and date. Accepted risk requires rationale, approver and review date. Never infer compliance from a checklist.

| ID | Task | Priority | Status | Acceptance evidence |
|---|---|---|---|---|
| ENG-001 | Complete repo, PRD and requirements baseline | High | NOT ASSESSED | Inventory and traceability |
| SEC-001 | Threat model and applicable security assessment | High | NOT ASSESSED | Threat model and mapped tests |
| QA-001 | Automated quality/security gates | High | NOT ASSESSED | Passing CI reports |
| OPS-001 | Deployment, rollback and recovery validation | High | NOT ASSESSED | Rehearsal or justified N/A |

Every finding must record severity, confidence, exact path/line, evidence, impact, applicable control, remediation, verification criteria, dependency, owner only if known and residual risk.

## Change control

Documentation changes may proceed safely. Production, credentials, personal data, network exposure, firmware, destructive migrations and persistent storage changes require explicit approval, backup, change plan and rollback. Do not claim fixes without implementation and verification. Reassess each audit cycle and preserve history.

## Review log

| Date | Result |
|---|---|
| 2026-12-14 | Standard roadmap baseline created; project-specific state remains NOT ASSESSED pending evidence-based review |


## Governance addendum — phased milestones and observability

This supplements the canonical roadmap and does not assert that controls are already implemented.

### Phased milestones

| Phase | Deliverable | Owner | Status | Dependencies | Acceptance evidence |
|---|---|---|---|---|---|
| 1. Baseline | Confirm scope, lifecycle, requirements/PRD traceability, architecture and ADRs | NOT ASSIGNED | NOT ASSESSED | Project context | Approved traceability and ADR record |
| 2. Engineering | Implement prioritized work with unit, integration and regression tests | NOT ASSIGNED | NOT ASSESSED | Phase 1 | Reproducible build and passing tests |
| 3. Assurance | Complete risk-appropriate SAST, SCA, secret, license and supply-chain checks | NOT ASSIGNED | NOT ASSESSED | Phase 2 | Scan evidence and dispositioned findings |
| 4. Release | Verify deployment, rollback, operational documentation and recovery | NOT ASSIGNED | NOT ASSESSED | Phase 3 | Release and rollback evidence |

### Operations, observability and incident response

Define project-appropriate health signals, structured logs, metrics, diagnostics, alert thresholds, audit events, retention limits and escalation/runbook links. Desktop/Windows utilities should expose safe operation outcomes, error diagnostics and update integrity without logging personal files or secrets. Define support collection boundaries and retention. Existing instrumentation and operational tests remain NOT ASSESSED until verified in source and runtime evidence.

### Release-gate evidence

Record build/test commands and results, SAST/SCA/secret/license outputs, applicable packaging/update integrity checks, SBOM and provenance where feasible, least-privilege CI review, deployment/rollback evidence and recovery evidence where stateful data exists. Apply NIST SSDF SP 800-218 v1.1, CWE classifications, SLSA and OpenSSF Scorecard practices; apply OWASP ASVS 5.0.0 only where web/API components exist, and relevant CIS/vendor guidance for the target platform. Do not claim compliance from this checklist. Status remains NOT ASSESSED until evidence, reviewer and review date are recorded.


## Project-specific engineering and security review — 2026-12-23

**Scope:** all five tracked file paths at main tree `bc3d0a22c4a8c11c744fcdf57d2a4019d8e86a12` enumerated; README.md, UPDATE.md, source_code and this roadmap read; Dependabot configuration also read. Static source review only. No Windows compilation, runtime or image testing performed; branch protection, historical secrets, dependency vulnerability state and releases NOT ASSESSED. Review: ChatGPT, 2026-12-23.

### Scope, traceability and architecture

Windows local console prototype; input path → image decode (System.Drawing) → iterative JPEG quality reduction in memory → separately selected output path. Trust boundaries: untrusted input image and paths, image decoder and encoder, local filesystem, user sharing of generated output. README.md and UPDATE.md are lightweight product requirements and maintenance policy; no standalone PRD is necessary at prototype scope. No server, web/API, database, container or telemetry in the reviewed source; ASVS/web-specific controls and infrastructure scans are N/A for this prototype. Windows hardening/vendor guidance applies to local process privileges and file access. Target size is best-effort per README; do not silently change this contract.

| Requirement | Trace | Tasks |
|---|---|---|
| IC-R01 | README lines 3, 11–26; JPEG output; preserve input and report target success or best effort | IC-F001, IC-F003 |
| IC-R02 | README lines 7, 26–28; safe handling of file formats, resource requirements and clear errors | IC-F002, IC-F003 |
| IC-R03 | UPDATE lines 19–27; reproducible packaged build, pinned dependencies, signed release and manual rollback | IC-F004 |
| IC-R04 | README line 28; source format metadata may not survive conversion; safe handling of user files | IC-F005 |

Proposed ADRs: local processing only; atomic non-overwriting output creation; bounded decode/encode resources; explicit machine-readable outcome; choose and document a supported Windows target before packaging. Require owner approval for changes to size semantics or replacement of System.Drawing.

### Prioritized canonical issue/remediation tracker

These IDs are implementation tasks mapped to SEC-001, QA-001 and OPS-001; no separate tracker created. Owner unknown/unassigned. All findings are static analysis; confidence stated per row. No fixes or tests claimed.

| ID / severity / confidence / controls | Evidence, impact and affected assets | Specific solution / dependency | Status and testable acceptance | Verification / reviewer-date / residual risk |
|---|---|---|---|---|
| IC-F001 / Medium / high / CWE-367; SSDF PW.5, PW.8 | source_code L148–169 checks output path and existing file, but L117–122 uses File.WriteAllBytes later. A file appearing between check and write can be overwritten; failed writes can leave partial output. Contradicts non-overwrite intent at L156–159; affects user images/files. | P1: create output using atomic no-overwrite semantics (FileMode.CreateNew or staged exclusive no-replace publication); prevent same-file/alias overwrite via exclusive creation, dispose streams, clean only output owned by this run on failures, do not delete pre-existing files. Dependency: IC-F004 test harness. | FIXED—UNVERIFIED; race test creates destination after preliminary validation; it must remain byte-identical. Existing output, source path/alias, denied write, missing parent and interrupted write preserve originals; successful JPEG is valid. | Staged CreateNew + Move(overwrite: false) and synthetic race test implemented 2026-12-25; [Windows smoke #2](https://github.com/binesheb/image_compression/actions/runs/51713059500) at `51ae62617a9386e41c258e924169fd5237ab29e5` VERIFIED for successful JPEG, source/target preservation, deterministic post-validation race, temporary stage cleanup; denied-write/interrupted-write and alias cases remain open; unusual filesystem semantics and interruption behavior need platform tests. |
| IC-F002 / Medium / high / CWE-400; SSDF PW.1, PW.5, PW.8 | source_code L55 decodes arbitrary input with Bitmap without explicit input byte/pixel limits; L68–103 allocates in memory and repeatedly saves, including ToArray copies. Local large/corrupt image can exhaust resources or delay completion; affects process/host availability. | P1: define conservative configurable byte/pixel/dimension limits; validate headers before full decode using supported safe decoder path, cap encode attempts and memory/time, dispose all resources, gracefully handle malformed/huge inputs. Review decoder support and security updates. Dependency: IC-F004. | OPEN; oversized and malformed fixtures rejected with bounded memory/time, no output created on input failure; normal images produce correct JPEG; measure runtime and peak memory on supported Windows. | Static only; ChatGPT 2026-12-23; decoder defects and resource limits vary by host. |
| IC-F003 / Medium / high / CWE-391; SSDF PW.5, PW.8 | source_code L9 declares void Main; L24–48, L57–65 and L78–89 return on failure without explicit nonzero exit; encoding at L74, L100 and GetEncoderInfo L184–195 are outside error handling. L87, L107, L111 floor KB via integer division. Automation cannot distinguish failure or best-effort oversize reliably; apparent displayed size can be misleading. | P1: return explicit documented exit/status codes for success, target-not-met, invalid input, decoder/encoder/output failure; report exact bytes and precise KB; preserve current best-effort behavior unless owner approves strict mode; handle expected exceptions without exposing sensitive paths. Dependency: IC-F004; align with IC-F001. | OPEN; OS exit-code tests for invalid paths/size, decoder error, output denied, exact target and oversize best effort; exact byte count equals written length; no success status on failed write. | Static only; ChatGPT 2026-12-23; device/codec exceptions and caller contracts require regression test. |
| IC-F004 / Medium / high / SSDF PO.3, PO.4, PS.2, PW.7, PW.8; SLSA and Scorecard practices | README L7, L27 identifies prototype; tree contains extensionless source_code, but no .csproj/.sln, target/runtime manifest, lock file, automated test suite, workflow, license or release packaging. UPDATE L19–27 promises validated release when packaged. Current source cannot be reproduced by a documented build as checked in. | P0: choose supported Windows .NET target and compatible System.Drawing package/runtime (or approved maintained alternative); make proper project and tests, pinned SDK/dependencies/lock where applicable, minimal read-only Windows CI with pinned actions, static and SCA/secret/license checks, artifact hash/SBOM/signing and provenance when packaged. Explicit license decision. | IN PROGRESS; clean Windows checkout restore/build/test with documented commands and exact tool/runtime versions, dependency review, approved licensing, image success/failure fixtures, artifact digest and release/rollback record. | Windows .NET 10 project, synthetic console smoke and lightweight CI added 2026-12-25; [Windows smoke #2](https://github.com/binesheb/image_compression/actions/runs/51713059500) at `51ae62617a9386e41c258e924169fd5237ab29e5`: Windows build and synthetic tests VERIFIED; selected SDK 10.0.405, 0 warnings and errors. License, packaging, signing and runtime servicing qualification remain open. |
| IC-F005 / Low / medium / SSDF PW.1, PW.8 | README L28 says metadata and transparency may be lost; source_code L55, L74, L100 uses Bitmap/JPEG encoding without explicit metadata policy or tests. Whether identifiers/location metadata survive is unverified; user may assume conversion sanitizes personal images. | P2: document exact supported metadata/orientation/transparency behavior, define explicit metadata preservation/stripping decision, default to privacy-preserving output if approved, no automatic upload, test with synthetic EXIF/GPS and transparency fixtures. Dependency: IC-F004 and owner decision. | OPEN; verify output metadata policy and orientation/color handling with fixtures; README accurately reflects measured behavior and warns against treating untested conversion as sanitization. | Static evidence; no metadata retention assertion; ChatGPT 2026-12-23; format/decoder differences remain. |

References: [NIST SSDF](https://csrc.nist.gov/pubs/sp/800/218/final), [CWE-367](https://cwe.mitre.org/data/definitions/367.html), [CWE-400](https://cwe.mitre.org/data/definitions/400.html), [Microsoft FileMode API](https://learn.microsoft.com/dotnet/api/system.io.filemode).

### Release milestones (owners unassigned)

| Phase | Dependency / tasks | Status | Gate |
|---|---|---|---|
| P0 reproducibility | IC-F004 | IN PROGRESS | Windows SDK/project/test harness and license decision |
| P1 safe core | IC-F001, IC-F002, IC-F003 after IC-F004 | IN PROGRESS | No-overwrite regression, resource bounds, correct exit/size reporting |
| P2 privacy and packaging | IC-F005 and P1 | OPEN | Verified metadata contract, clean packaged release and dependency review |
| P3 release qualification | P0–P2 | BLOCKED | Passing Windows regression suite, signed/hash-verified artifacts and documented rollback; no unresolved release-blocking issues |

Operational observability: record exact version, structured outcome/exit code, precise output bytes and user-safe errors; don't log image contents or unnecessary paths. Keep originals, create separate output, and revert to a known-good artifact for rollback. No stateful service/database or deployment network; backup/restore and host infrastructure gates do not apply except preserving input and previous release. All remaining runtime/platform controls and GitHub settings remain NOT ASSESSED. Recheck these five IDs in subsequent cycles; the same rows must be updated with linked implementation evidence and reviewer/date, not duplicated.


### Dependency configuration evidence

`.github/dependabot.yml` was retrieved and inspected in this cycle. Its configured ecosystem/directory must be reconciled against the actual .NET project manifest introduced by IC-F004; a Dependabot file by itself is not proof that dependencies are scanned.


### Verification evidence — 2026-12-25

Reviewer: ChatGPT. Exact code commit `51ae62617a9386e41c258e924169fd5237ab29e5`: [Windows workflow #2](https://github.com/binesheb/image_compression/actions/runs/51713059500) completed successfully on Windows with SDK 10.0.405 selected by global.json. Release build: 0 warnings, 0 errors. Synthetic test invokes the console entry point and asserts JPEG decoding, target limit, source preservation, existing destination rejection, deterministic destination creation between validation and publication, byte-identical competing output, and temporary stage cleanup. IC-F001 tested non-overwrite control VERIFIED; overall finding remains FIXED—UNVERIFIED for untested denied-write, unusual alias/filesystem and interrupted-write cases. IC-F004 build/test foundation VERIFIED; full deployment/license/signing qualification IN PROGRESS. No user files used, release or physical deployment performed, nor IC-F002/F003/F005 closed.

### IC-F003 outcome repair — 2026-12-28

Current main `a8fb3745ea50dc26341a218df737d4c75fb9cb93` returned exit 0 for validation and encoder/output failures because Main returned void. Implement explicit exit 0 (written within target), 2 (invalid input/path/size), 3 (written best effort above target), and 4 (decode/encode/output I/O failure); report exact byte counts, retain staged non-overwriting publication and the existing best-effort policy. Added synthetic smoke checks for successful exit and bytes, invalid size/missing input/corrupt image, existing/source path refusal, and an unattainable target. No real personal image was used. Windows CI required; local environment lacks .NET Windows Desktop runtime. IC-F002 resource caps, IC-F005 metadata policy, unusual filesystem and full packaging/license/signing gates remain open.


### IC-F003A — validate output destination before image decoding (2026-12-31)

Existing IC-F001/F002/F003 safe output and explicit validation requirements; owner's 18:09 IST direction permits routine PRD-aligned fixes without repeat approval. Base `d81bc7c9dfe1713af93b48750c4c2df334d06c05`. The CLI previously decoded and encoded the source before asking for the output path; an existing directory was not rejected until staged publication failed. Validate output immediately after size input, reject an existing directory and missing parent with exit 2, catch path-too-long as invalid. Keep atomic CreateNew/Move(overwrite:false) publication and existing source/destination preservation and best-effort behavior. Synthetic tests use corrupt input with invalid targets to prove validation occurs before decoding, no staged output, full Windows smoke. No real user images, production release, input-limit or metadata policy change.

Verification: exact code `d44d2ae7611ccd2f0a1e81b7395353a55303ca93`, [Windows smoke 52974664049](https://github.com/binesheb/image_compression/actions/runs/52974664049) passed build and synthetic CLI tests. Existing directory and missing-parent output return invalid-input exit 2 even with corrupt input; no temporary stage; normal JPEG, exact size, corrupt decoder, concurrent destination/source preservation tests passed. IC-F003A VERIFIED; resource cap, metadata policy, licensing and release packaging remain open. No real images, release or deployment.

### IC-F002A — avoid a second encoded JPEG buffer (2 Jan 2027)

Existing IC-F002 resource and IC-F001 output-safety requirements; routine owner-approved maintenance. Base `a245ad1a7e2fc5fe28d2a6da0b37bf03ce2d11a5`. Rewind and copy the existing JPEG memory stream directly to the exclusively created temporary output instead of allocating an additional full-sized byte array. Preserve the original quality search, exact byte-count reporting, exit codes, output staging and no-replace publication. Extend the synthetic Windows smoke to interrupt a copy after a partial write and verify that no output or temporary stage remains, source bytes stay unchanged and a competing destination remains intact. Current open PRs #1 and #2 address unrelated/superseded validation/quality-loop concerns and are not merged. Status: IMPLEMENTED—VERIFICATION PENDING. No input byte/pixel limits, memory benchmark, codec/metadata policy, physical deployment or packaged release qualified.

Verification (2 Jan 2027): exact source `ee182fe1c3e1adf12b99817fe9f4e505827c255c`, [Windows smoke 53270008387](https://github.com/binesheb/image_compression/actions/runs/53270008387), release build succeeded with zero warnings/errors and full synthetic CLI smoke passed. Valid JPEG, exact bytes and exit codes, source/existing/concurrent destination preservation and interrupted-copy cleanup passed. Source no longer uses a duplicate full JPEG array at publication. IC-F002A VERIFIED SOURCE/CI only; no actual memory benchmark, decode resource limit, metadata guarantee, release or personal images. IC-F002/F005 and packaging remain open.
