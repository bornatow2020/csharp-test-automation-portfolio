---
name: new-feature
description: "Runs the BDD test workflow for one feature of the demo app: design scenarios with the Playwright MCP, wait for the user's approval, implement with Reqnroll and Playwright for .NET, run and review."
argument-hint: "<feature, e.g. product sorting>"
disable-model-invocation: true
---

Create BDD tests for this feature: $ARGUMENTS

Work through these stages in order. Delegate each stage to the named project
subagent; do not do its work yourself.

1. **Design.** Use the `test-designer` subagent to explore the feature and write
   the feature file.
2. **Approval gate.** Show me the complete feature file and the designer's notes.
   Then stop and wait. If I ask for changes, update the feature file and show it
   again. Continue only after I explicitly approve it.
3. **Implementation.** Use the `test-implementer` subagent. Pass it the feature
   file path and the designer's locator notes.
4. **Review.** Use the `test-reviewer` subagent on every file the implementer
   created or changed.
5. **Fix.** If the review has "must fix" findings, send them to the
   `test-implementer` once and let it re-run the tests.
6. **Summary.** Tell me which files changed, the final `dotnet test` result, any
   open review points, and suggest a commit message in English. Do not commit:
   I review the diff and commit myself.
