# Contributing to Invoice Generator API

Thanks for considering contributing to this project. We welcome improvements, bug fixes, and new features that make sense for the project's scope.

## Before You Start

Take a look at the existing code to understand the architecture and coding style. This project follows a clean layered architecture with specific conventions that keep things maintainable.

## Code Standards

Follow the established patterns in the codebase:

- Use PascalCase for classes, methods, and properties
- Use camelCase with underscore prefix for private fields (`_fieldName`)
- Keep async/await for all I/O operations
- Use structured logging with proper context

## Submitting Changes

1. Fork the repository
2. Create a feature branch from `main`
3. Make your changes following the existing code style
4. Write clear commit messages explaining what and why
5. Test your changes thoroughly
6. Submit a pull request with a description of what you changed and why it matters

## Pull Request Guidelines

Your PR should:

- Explain what problem it solves or what feature it adds
- Include meaningful commit messages, not just "fixed stuff" or "updates"
- Not introduce performance regressions or slower response times
- Follow the existing architecture patterns
- Actually improve something—don't submit changes just for the sake of changing things

I'll review it and provide feedback. If it makes the project better and fits the architecture, we'll merge it.

## What We're Looking For

- Bug fixes with clear explanations
- Performance improvements with measurable benefits
- New features that align with the project's purpose
- Better error handling or logging
- Documentation improvements
- Code that actually works and has been tested

## What We're Not Looking For

- Breaking changes without very good reason
- Code that makes things slower or more complex for no benefit
- Style changes that don't improve readability
- Features that don't fit the project scope
- Untested code

Keep it simple, keep it clean, and make sure it actually works. That's all we ask.