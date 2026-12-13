---
name: writing-a-skill
description: "Use when a skill is missing, wrong or out of date, or when you build a feature with a pattern others will repeat."
metadata:
  scope: shared
---

# Writing a skill

## The rule

A skill is a folder in `.agents/skills` named for the job, holding a `SKILL.md` in the open Agent Skills format, so any agent can load it. Skills describe how things are done here today. When the way we do something changes, the skill changes in the same pull request as the code.

The skills grow with the solution. When you build a feature that brings a pattern someone will repeat (a new kind of integration, a background job, a payment provider), it gets a skill in the same change, written from the code you just added.

Frontmatter:

| Field | Rules |
| --- | --- |
| `name` | Lowercase letters, digits and hyphens, at most 64 characters, the same as the folder |
| `description` | One line in double quotes, under 150 characters, starting "Use when" and naming the situations that should load it. Every agent reads every description in every session, so keep it short |
<!--#if (false) -->
| `metadata.scope` | `shared` (the same in every Lean Mean Clean Apps template), `presentation` (this presentation layer only), or, in the template repositories only, `repository` and `maintainer`. Skills you add for your own features can use `shared` |
<!--#else -->
| `metadata.scope` | `shared` (not tied to one layer) or `presentation` (this presentation layer only). Skills you add for your own features can use `shared` |
<!--#endif -->

The body uses the same sections every time: **The rule**, **Steps**, **Example** (the pattern in a sentence, then the path of a real file that shows it), **Don't** (mistakes we've actually made), **Check** (commands that prove it). Keep it under 500 lines; move long material into a `references/` folder beside `SKILL.md`.

## Steps

1. Look for an existing skill first; extend it rather than adding a near-duplicate.
2. Write the skill from the code as it is. Point at real files by path instead of pasting them. Add a snippet only when no single file shows the point, and keep it to 10 lines or fewer.
3. Point to related skills by name in backticks (`testing`) instead of repeating them.
4. Add it to the skills index in `CLAUDE.md` with a one-line "Use it when you...". Claude Code finds skills through that index.
5. Check the format against the table above: the name matches the folder, the description says when to use it, and the file opens with the `---` frontmatter block.

## Don't

- Write a skill for a plan or a pattern the code doesn't follow yet.
- Cite decisions, tickets or dates. The skill is the current answer, not its history.
- Paste a whole class or test into a skill. It goes stale the day the file changes.
- Put jokes in a skill.
- Give a skill a vague description; the description is what makes an agent load it.
- Leave a skill describing code that has changed. Fix the skill or the code in the same change.

## Check

``` bash
head -6 .agents/skills/<name>/SKILL.md   # name, description and scope are there
wc -l .agents/skills/<name>/SKILL.md     # under 500 lines
grep -o '`[a-z][^`]*/[^`]*\.[a-z]*`' .agents/skills/<name>/SKILL.md   # every path it names exists
```
