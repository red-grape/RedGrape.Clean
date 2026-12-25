# Repository guidance for OpenCode

This repository is a .NET Clean Architecture template. Keep agent work focused and low-noise.

## Token-saving rules
- Prefer targeted reads (`grep`, `glob`, then `read`) over opening large directories or files.
- Read only the files needed for the current task.
- Summarize findings briefly; avoid restating file contents unless necessary.
- When inspecting multiple independent files, read them in parallel.
- Do not re-read files that have already been inspected unless the context changed.
- Use precise file paths in responses.

## Working style
- Preserve the existing template structure and naming unless the user asks for a change.
- Treat `working/content/RedGrape.Clean.Template/` as the main source of template code.
- `working/RedGrape.Templates.csproj` controls packing and template metadata.
- Avoid destructive actions unless explicitly requested.

## Good first checks
- `README.md` for package usage.
- `working/RedGrape.Templates.csproj` for packaging settings.
- `working/content/RedGrape.Clean.Template/` for actual template source.

## Response style
- Be direct and concise.
- If a question can be answered from the repo, answer it rather than asking for clarification.
- If a decision is required, ask only the minimum necessary question.


## Development Workflow
1. **Issue Selection**
   - Ask for the GitHub issue number before starting development.
   - Fetch and read the issue details from GitHub.
   - Review the issue description, requirements, and acceptance criteria before making changes.

2. **Branch Management**
   - Create a new branch for the issue.
   - Use the following naming convention: `b<issue-number>`.
   - Example: `b123`.

3. **Implementation**
   - Implement the changes according to the issue requirements.
   - Follow the existing project architecture and coding conventions.
   - Do not make unrelated changes.

4. **Review Before Commit**
   - After implementation, show me all changes for review.
   - Do not commit until I explicitly approve the changes.
   - Address my feedback before creating the commit.

5. **Push Restrictions**
   - Never push changes to the remote repository without my explicit permission.
   - This restriction applies even after a commit has been created.
   - Wait for my confirmation before every push.
   
## create GitHub Issue
	- Print the description and body.
