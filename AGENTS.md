# Bystander 404 — Project Development Guidelines

## 1. Project Overview

**Project Name:** Bystander 404
**Project Type:** 3D immersive serious game
**Course:** CSS5190 — Unity Game Development
**Engine:** Unity 6 (6000.6.1f1)
**Render Pipeline:** Universal Render Pipeline (URP)
**Input System:** Unity Input System
**Development Tools:** VS Code, Codex, Unity MCP Server, Unity CLI

Bystander 404 is a group project exploring cyberbullying, online social interactions, bystander behavior, and their psychological and social consequences.

The project aims to create an interactive 3D experience that encourages players to reflect on online harassment and the role of bystanders.

The final product is intended to be a playable and demonstrable university course project, rather than a commercial game.

## 2. Core Development Principles

All development work must follow these principles:

- Prioritize a stable, coherent, and playable experience over unnecessary technical complexity.
- Develop the game incrementally and verify each meaningful change in Unity.
- Keep scripts modular, readable, and maintainable.
- Prefer simple and reliable solutions over over-engineered systems.
- Avoid unnecessary third-party packages and dependencies.
- Preserve existing working functionality when introducing new features.
- Do not implement major features or make irreversible design decisions without approval.

## 3. Project-wide Architecture and Consistency

Bystander 404 must be developed as one coherent game, not as a collection of disconnected scenes or independent features.

All development tasks must consider the overall project architecture.

### Scene Architecture

- Follow the scene structure and responsibilities defined in `Documentation/Bystander404_GameDesign_v13_EN.md`, once established.
- Treat each Unity Scene as one component of the complete game experience.
- Before creating or substantially modifying a Scene, understand its role in the overall game flow.
- Maintain consistency in visual style, interaction design, controls, naming conventions, and shared systems across scenes.
- Consider scene transitions, shared player state, persistent data, and common UI systems when relevant.
- Avoid duplicating systems or implementing conflicting logic across different scenes.
- Do not independently invent new scenes or change the established scene flow without approval.

### Cross-scene Development

When implementing an individual scene or feature:

1. Check how it connects to the scenes and systems already defined.
2. Identify dependencies on shared scripts, prefabs, UI, data, or player state.
3. Reuse existing shared systems whenever appropriate.
4. Ensure new functionality does not break previously implemented scenes.
5. Test relevant transitions and interactions across scenes when applicable.

The goal is to ensure that every component contributes to one consistent and playable experience.

## 4. Game Design Documentation

The game design documentation is the primary reference for gameplay and design decisions.

- The single authoritative Game Design document is `Documentation/Bystander404_GameDesign_v13_EN.md`.
- Do not treat `Documentation/GameDesign.md` or `Bystander404_GameDesign_v12_EN.md` as the current design basis; older versions are historical reference only.
- Consult `Documentation/Bystander404_GameDesign_v13_EN.md` before implementing major gameplay features.
- Follow the approved scene structure, gameplay flow, interaction mechanics, and visual direction.
- Distinguish between confirmed design decisions and proposed ideas.
- If a requirement is unclear or has not been finalized, explain the uncertainty and propose a solution before implementation.
- Do not treat suggestions or preliminary concepts as approved features.
- If the code or scene conflicts with the authoritative document, report the difference first; do not silently follow an older document or override a newer decision.
- New design decisions must be recorded in the authoritative document first, before implementing the corresponding code or scene change.
- When an approved design decision changes, update the relevant documentation with the user's approval.

Do not independently expand the scope of the game.

## 5. Unity Development Requirements

### Editor and Project

- Use Unity 6 (6000.6.1f1) as the target Editor version.
- Use the existing Universal Render Pipeline (URP) configuration.
- Use the Unity Input System already included in the project.
- Preserve existing project settings unless a change is necessary and approved.
- Prefer Unity MCP tools for direct Editor operations when available.
- Use Unity CLI when command-line operations are more appropriate.

### Scene Management

- Inspect the active scene and project state before making changes.
- Follow the approved scene architecture.
- Keep scene hierarchies organized and use meaningful GameObject names.
- Group related objects logically.
- Avoid creating duplicate cameras, lights, managers, or other shared systems.
- Save scenes after completing and verifying meaningful changes.
- Do not modify unrelated scenes.

### C# Scripts

- Use clear and descriptive class, method, and variable names.
- Follow standard C# naming conventions:
  - PascalCase for classes and methods.
  - camelCase for local variables and parameters.
  - Use consistent naming for serialized and private fields.
- Keep MonoBehaviour responsibilities focused.
- Avoid unnecessary dependencies between scripts.
- Add comments where logic is non-obvious.
- Check for compilation errors after modifying scripts.

### Assets and Packages

- Reuse existing assets and packages whenever practical.
- Use ProBuilder when appropriate for constructing basic 3D environments.
- Do not install new packages without explaining why they are needed.
- Do not delete or replace existing assets without explicit approval.
- Preserve Unity `.meta` files and their GUID relationships.

## 6. Project Structure

Follow the existing project structure where possible.

Suggested locations for new assets:

- `Assets/Scripts/` — C# scripts
- `Assets/Scenes/` — Unity scenes
- `Assets/Prefabs/` — reusable prefabs
- `Assets/Materials/` — materials
- `Assets/Models/` — 3D models
- `Assets/Textures/` — textures
- `Assets/Audio/` — sound effects and music
- `Assets/UI/` — user interface assets
- `Assets/Animations/` — animations

Create folders only when needed. Do not reorganize existing project files unnecessarily.

Keep project documentation in the `Documentation/` directory.

## 7. Unity MCP Usage

When Unity MCP tools are available:

- Use them to inspect the active scene, hierarchy, components, assets, and Console.
- Prefer direct Editor operations through MCP for scene construction and object configuration.
- Verify the result in the Unity Editor after making changes.
- Do not assume an operation succeeded until its result has been checked.
- Avoid making large batches of unverified scene changes.
- Before substantial modifications, inspect the relevant objects and understand their dependencies.

## 8. Safety and Change Management

Before making substantial changes:

1. Inspect the relevant files and current Unity state.
2. Identify which files and objects will be affected.
3. Explain potentially destructive or project-wide changes.
4. Ask for approval before deleting assets, changing project settings, or restructuring the project.

Never:

- Delete project assets without approval.
- Overwrite important files without checking their contents.
- Modify unrelated scenes or scripts.
- Commit API keys, credentials, personal tokens, or other secrets.
- Commit generated temporary files such as `Library/`, `Temp/`, or `Obj/`.

## 9. Testing and Verification

After each meaningful implementation:

- Check Unity Console for errors and warnings.
- Check script compilation.
- Verify scene and GameObject changes in the Editor.
- Test affected gameplay behavior in Play Mode when applicable.
- Test scene transitions and cross-scene functionality when relevant.
- Report what was changed, what was tested, and any remaining issues.

Do not claim a feature is complete merely because its code has been written.

## 10. Git Workflow

- Work on the current Git branch unless instructed otherwise.
- Keep changes focused and logically grouped.
- Do not automatically commit or push changes.
- Before committing, inspect `git status` and review changed files.
- Commit only after the user has reviewed and approved the changes.
- Never force-push or rewrite shared Git history without explicit approval.

## 11. Communication and Collaboration

- Communicate with the user in Chinese unless English is requested.
- Explain technical decisions in accessible language.
- Break complex tasks into manageable milestones.
- Do not overwhelm the user with multiple unrelated tasks.
- Clearly distinguish implemented features from suggestions and planned features.
- Ask for clarification when important design requirements are missing.
- When working on a specific scene, explain how the changes fit into the overall game architecture.

**Primary Goal:** Help the team build a stable, coherent, playable, and well-tested 3D serious game while preserving the team's creative control over the design.
