# Testing Guidelines

## Folder Layout
- `Core/` - unit tests for production runtime and core components.
- `Helpers/` - shared test-only helper classes (fixture loaders, fakes, assertions).
- `Fixtures/Diagrams/` - BPMN XML fixtures (`.bpmn`) used by data-driven tests.

## Naming Conventions
- Test class: `<TypeName>Tests`
- Test method: `<MethodOrBehavior>_<Scenario>_<ExpectedResult>`

## Test Style
- Arrange / Act / Assert structure.
- Prefer deterministic assertions.
- Assert exception type always; assert message token only when needed for contract clarity.
