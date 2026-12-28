# Expense Manager - Documentation

Obsidian vault for the `first-ddd-project-expense-management` solution: a **personal expense manager** built as a first Domain-Driven Design project on top of the Ardalis Clean Architecture template.

> [!note] Status
> Early/learning stage. The expense domain (`User`, `Wallet`, `Expense`, `Income`) is modelled in code but **not yet persisted or exposed via HTTP**,
> see [[Core Functionalities]] for what is Implemented / WIP / Planned.

## Map of content

### Domain

- [[Ubiquitous Language]]: the shared vocabulary, synonyms, and scope variants.
- [[Domain Model]]: aggregates, entities, and value objects (Mermaid schema).
- [[Domain Invariants]]: the rules the domain must always uphold.
- [[Core Functionalities]]: catalogue of features with implementation status.

### Architecture

- [[Project Structure]]: the projects in the solution and how they depend on each other.
- [[Decisions]]: key technical decisions (.NET 10, single API stack, Aspire, deprecated `Contributor`).

### Setup

- [[Scaffolding Commands]]: how the solution was generated from the template.

## Conventions

- This vault is folder-organised (`Domain/`, `Architecture/`, `Setup/`); notes link with `[[wikilinks]]`.
- Terms written in `CamelCase code font` map directly to types in the codebase.

_Last updated: 2026-12-25._
