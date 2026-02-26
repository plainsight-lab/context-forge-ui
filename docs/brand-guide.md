# Context-Forge Brand Guide

**Version:** 0.1 — February 2026
**Owner:** PlainSight Labs

This document is licensed under [Creative Commons Attribution 4.0 International (CC BY 4.0)](https://creativecommons.org/licenses/by/4.0/). You may share and adapt it with attribution.

**The logo and registration mark are not covered by this license.** The SVG assets (`appicon.svg`, `appiconfg.svg`, `cf_symbol.svg`) are © 2026 PlainSight Labs, all rights reserved. See `LICENSE` and `docs/licensing.md`.

---

## 1. Identity

### Name

**Context-Forge** — hyphenated, both words capitalised. Never `ContextForge`, `context-forge`, or `Contextforge`.

### Tagline

> Structured research instrument for high-stakes reasoning

Spectral italic, 13px, `ink-muted`. Used only in full lockup contexts; never on UI chrome.

### Symbol

Cartographic registration mark: two concentric circles with crosshairs that terminate at the inner circle. A rust center dot is the only colour element; it grounds the mark.

The symbol communicates calibration against a fixed reference frame — not exploration, not measurement. Precision and stillness, not motion.

**Source file:** `src/ContextForge.UI/Resources/Images/cf_symbol.svg`
**App icon foreground:** `src/ContextForge.UI/Resources/appiconfg.svg`

#### Stroke weights by render size

| Display size | Stroke width | Notes |
|---|---|---|
| 40px+ | 1px | Fine — full detail readable |
| 24px | 1.5px | Standard UI use |
| 16px | 2px | Compensate for pixel density |
| On dark surface | 1.5px, `#F5F0E8` stroke | Invert ink; rust dot unchanged |

#### Wordmark lockup

Playfair Display Medium (500), 40px, letter-spacing −0.02em. The hyphen renders in rust (`#8B4513`) at Regular weight (400). Symbol sits to the left at 56×56px with 48px gap to wordmark.

---

## 2. Colour System

Warm parchment base — paper in tone, not texture. Accents appear only where information-bearing: constraint, hypothesis, or confirmation. No decorative colour use.

### Surfaces

| Token | Hex | Role |
|---|---|---|
| `paper` | `#F5F0E8` | Primary background |
| `surface-1` | `#EDE8DC` | Recessed panels, sidebars, top bar |
| `surface-2` | `#E4DDD0` | Input wells, deeper panels |
| `surface-3` | `#D8D0C4` | Borders, dividers, inactive fills |

### Ink

| Token | Hex | Role |
|---|---|---|
| `ink-primary` | `#1A1612` | Primary text, headings, symbol stroke |
| `ink-secondary` | `#4A4540` | Body text, trace values |
| `ink-muted` | `#8A8070` | Labels, annotations, UI chrome |
| `ink-ghost` | `#B8AFA0` | Structural rules, placeholder text |

### Semantic accents

Each accent has a full-opacity value for borders and text, and a soft (low-opacity) value for background fills.

| Token | Hex | Soft | Meaning |
|---|---|---|---|
| `rust` | `#8B4513` | `#A0522D55` | Constraint / warning / contested |
| `navy` | `#2E4057` | `#2E405722` | Hypothesis / simulation / counterfactual |
| `verdant` | `#3D5A3E` | `#3D5A3E22` | Validated / confirmed |

**Rule:** Never use an accent colour for general decoration. Use rust only when a constraint is active. Use navy only for hypothesis or simulation content. Use verdant only for confirmed or validated state.

---

## 3. Typography

Three typefaces. Each has a defined role; they do not substitute for one another.

### Playfair Display — Display / Headers

Serif. Used for section headers, reasoning block titles, wordmark.

| Weight | CSS | Avalonia AXAML | Use |
|---|---|---|---|
| Regular (400) | `font-weight: 400` | `FontFamily="fonts:CfFonts#Playfair Display"` | Italic subheadings |
| Medium (500) | `font-weight: 500` | `FontFamily="fonts:CfFonts#Playfair Display" FontWeight="Medium"` | Headers, wordmark |
| Italic (400i) | `font-style: italic` | `FontFamily="fonts:CfFonts#Playfair Display" FontStyle="Italic"` | Subordinate display |

### Spectral — Body / Reasoning

Serif. Used for all prose: reasoning output, annotations, input placeholders, tagline.

| Weight | CSS | Avalonia AXAML | Use |
|---|---|---|---|
| Light (300) | `font-weight: 300` | `FontFamily="fonts:CfFonts#Spectral" FontWeight="Light"` | Long-form, reduced weight |
| Regular (400) | `font-weight: 400` | `FontFamily="fonts:CfFonts#Spectral"` | Primary body text |
| Medium (500) | `font-weight: 500` | `FontFamily="fonts:CfFonts#Spectral" FontWeight="Medium"` | Emphasis within body |
| Italic (400i) | `font-style: italic` | `FontFamily="fonts:CfFonts#Spectral" FontStyle="Italic"` | Tagline, annotations, callouts |

### JetBrains Mono — Labels / Taxonomy / UI Chrome

Monospace. Used for all metadata, labels, section identifiers, session IDs, confidence values, button text, nav tabs.

| Weight | CSS | Avalonia AXAML | Use |
|---|---|---|---|
| Light (300) | `font-weight: 300` | `FontFamily="fonts:CfFonts#JetBrains Mono" FontWeight="Light"` | Ghost/muted chrome |
| Regular (400) | `font-weight: 400` | `FontFamily="fonts:CfFonts#JetBrains Mono"` | Standard labels |
| Medium (500) | `font-weight: 500` | `FontFamily="fonts:CfFonts#JetBrains Mono" FontWeight="Medium"` | Active labels, buttons |

### Type scale

| Token | Size | Use |
|---|---|---|
| `xs` | 11px | Registration labels, mono chrome |
| `sm` | 13px | Annotations, trace values, constraint items |
| `base` | 16px | Body text |
| `md` | 18px | Lead text |
| `lg` | 22px | Section headers |
| `xl` | 30px | Display small |
| `2xl` | 40px | Wordmark |

---

## 4. UI Components

### State tags

Inline chips that communicate the epistemic state of a block. JetBrains Mono, 11px, border `1px solid currentColor`, padding `3px 8px`, radius 2px. Each tag includes a 5px filled dot before the label.

| Variant | Text colour | Border | Background |
|---|---|---|---|
| Neutral / Structural | `ink-muted` | `ink-ghost` | Transparent |
| Constraint active | `rust` | `rust` | `rust-soft` |
| Hypothesis | `navy` | `navy` | `navy-soft` |
| Validated | `verdant` | `verdant` | `verdant-soft` |

### Annotation callouts

Left-border block used to surface assumptions and constraints inline within reasoning. Border 2px, background at soft opacity, body in Spectral 13px, label in JetBrains Mono 11px.

| Type | Border / label colour | Background |
|---|---|---|
| Assumption | `navy` | `navy-soft` |
| Constraint | `rust` | `rust-soft` |

### Buttons

JetBrains Mono, 11px Medium, uppercase, letter-spacing 0.1em, radius 3px, `1px solid` border.

| Variant | Background | Text | Border |
|---|---|---|---|
| Primary | `ink-primary` | `paper` | `ink-primary` |
| Secondary | Transparent | `ink-secondary` | `surface-3` |
| Ghost | Transparent | `ink-muted` | None |

Hover: primary darkens to `ink-secondary`; secondary fills to `surface-2`; ghost text lifts to `ink-secondary`. No other hover animation.

### Input fields

Background `surface-2`, border `surface-3`, radius 3px, Spectral 16px, `ink-primary` text. Focus: border lifts to `ink-secondary`, background lifts to `surface-1`. No box-shadow, no outline ring.

Label above input: JetBrains Mono, 11px, `ink-muted`, uppercase, letter-spacing 0.08em.

### Confidence bars

3px track in `surface-3`. Fill: `ink-secondary` (default), `rust` (contested), `navy` (hypothesis). Label in JetBrains Mono 11px `ink-muted`; value right-aligned in `ink-secondary`. Transition: 400ms ease on width change.

---

## 5. Interface Layout

### Three-column instrument panel

The primary layout. The human sees declared inputs, live reasoning, and provenance trace simultaneously — nothing is hidden behind tabs.

```
┌─────────────────────────────────────────────────────────────────────┐
│  Top bar (44px)  — symbol + wordmark + session ID | nav | status    │
├──────────────┬──────────────────────────────────┬───────────────────┤
│  Left (240px)│  Center (flex)                   │  Right (220px)    │
│              │                                  │                   │
│  Research    │  Reasoning surface               │  Decision trace   │
│  scope       │                                  │                   │
│              │  Heading (Playfair Medium)        │  CONFIDENCE       │
│  ACTIVE      │  Body paragraphs (Spectral)      │  ASSUMPTION       │
│  CONSTRAINTS │                                  │  CONSTRAINT       │
│              │  ┌─ Hypothesis block ──────────┐ │  SOURCES          │
│  ANALYSIS    │  │  HYPOTHESIS — label (navy)  │ │  SIMULATION BASIS │
│  SCOPE       │  │  Italic body                │ │  HUMAN AUTHORITY  │
│              │  └─────────────────────────────┘ │                   │
├──────────────┴──────────────────────────────────┴───────────────────┤
│  Input bar — textarea (Spectral) | + Constraint | Analyze →         │
└─────────────────────────────────────────────────────────────────────┘
```

**Column separators:** 1px `ink-ghost` vertical rules.

**Top bar:** `surface-1`, 44px, bottom border 1px `ink-ghost`. Symbol (18px) + wordmark (Playfair Medium 15px) + session ID (JetBrains Mono 11px `ink-muted`) left-aligned. Nav tabs centre. Status dot + label right-aligned.

**Left panel:** `surface-1`. Section labels in JetBrains Mono 11px uppercase `ink-muted` with 1px `ink-ghost` underline. Constraint items: rust left-border 2px, `rust-soft` background. Scope items: 4px bullet dot.

**Center panel:** `paper`. Padding 24px / 20px. Reasoning blocks separated by spacing only — no borders between blocks. Hypothesis/simulation branches: navy left-border 2px, `navy-soft` background. Inline assumption highlights: `navy-soft` background, 1px `navy` underline.

**Right panel:** `surface-1`. Trace entries separated by 1px `surface-3` bottom borders. Contested values in `rust`; hypothesis values in `navy`; neutral values in `ink-secondary`.

**Input bar:** `surface-1`, top border 1px `ink-ghost`. Textarea background `surface-2`. Buttons stack vertically, right-aligned to textarea bottom edge.

---

## 6. Motion

Motion is functional, never decorative. No hover animations. No micro-interactions for delight. State changes communicate; they do not perform.

| Type | Timing | Behaviour |
|---|---|---|
| Fast (focus, hover state) | 150ms ease | Border colour, background fill |
| Base (panel state change) | 250ms ease | Cross-fade between states — no spring, no bounce |
| Slow (confidence, content reveal) | 400ms ease | Opacity fade-in; confidence bar fill |

### Output rendering

Text renders line-by-line at reading pace. ~28 characters per second, no easing — printer speed, not chatbot speed. Communicates deliberate output. No character-by-character animation; the reasoning block structure arrives, then the text fills.

---

## 7. Voice and Tone

The interface speaks precisely and without affect. No conversational warmers. No exclamations. Status is stated; uncertainty is quantified; refusals are named by their cause.

### Use

- `Assumption surfaced`
- `Constraint active`
- `Confidence: 0.91 — structural claim`
- `Confidence: contested` / `bounded` / `uncertain`
- `Output is advisory. Decision not yet exercised.`
- `Refusal: jurisdictional ambiguity`

### Avoid

- ~~How can I help you today?~~
- ~~I noticed something interesting here!~~
- ~~Great question! Let me think through this…~~
- ~~I can't help with that~~ — name the actual constraint
- ~~Analysis complete!~~ — state what was found, not that a process finished

---

## 8. Design Tokens Reference

For direct use in CSS, XAML, or code.

### CSS custom properties

```css
:root {
  /* Surfaces */
  --cf-paper:        #F5F0E8;
  --cf-surface-1:    #EDE8DC;
  --cf-surface-2:    #E4DDD0;
  --cf-surface-3:    #D8D0C4;

  /* Ink */
  --cf-ink-primary:  #1A1612;
  --cf-ink-secondary:#4A4540;
  --cf-ink-muted:    #8A8070;
  --cf-ink-ghost:    #B8AFA0;

  /* Accents */
  --cf-rust:         #8B4513;
  --cf-rust-soft:    #A0522D55;
  --cf-navy:         #2E4057;
  --cf-navy-soft:    #2E405722;
  --cf-verdant:      #3D5A3E;
  --cf-verdant-soft: #3D5A3E22;

  /* Typography */
  --cf-font-display: 'Playfair Display', Georgia, serif;
  --cf-font-body:    'Spectral', Georgia, serif;
  --cf-font-mono:    'JetBrains Mono', 'Courier New', monospace;

  /* Type scale */
  --cf-text-xs:   0.6875rem;  /* 11px */
  --cf-text-sm:   0.8125rem;  /* 13px */
  --cf-text-base: 1rem;       /* 16px */
  --cf-text-md:   1.125rem;   /* 18px */
  --cf-text-lg:   1.375rem;   /* 22px */
  --cf-text-xl:   1.875rem;   /* 30px */
  --cf-text-2xl:  2.5rem;     /* 40px */

  /* Spacing (4px base) */
  --cf-space-1:  0.25rem;   /*  4px */
  --cf-space-2:  0.5rem;    /*  8px */
  --cf-space-3:  0.75rem;   /* 12px */
  --cf-space-4:  1rem;      /* 16px */
  --cf-space-5:  1.5rem;    /* 24px */
  --cf-space-6:  2rem;      /* 32px */
  --cf-space-8:  3rem;      /* 48px */
  --cf-space-10: 4rem;      /* 64px */

  /* Motion */
  --cf-transition-fast:   150ms ease;
  --cf-transition-base:   250ms ease;
  --cf-transition-slow:   400ms ease;

  /* Structure */
  --cf-radius-sm:   2px;
  --cf-radius-base: 3px;
  --cf-rule:        1px solid var(--cf-ink-ghost);
}
```

### Avalonia AXAML colours (`Assets/Styles/Colors.axaml`)

```xml
<Color x:Key="CfPaper">#F5F0E8</Color>
<Color x:Key="CfSurface1">#EDE8DC</Color>
<Color x:Key="CfSurface2">#E4DDD0</Color>
<Color x:Key="CfSurface3">#D8D0C4</Color>
<Color x:Key="CfInkPrimary">#1A1612</Color>
<Color x:Key="CfInkSecondary">#4A4540</Color>
<Color x:Key="CfInkMuted">#8A8070</Color>
<Color x:Key="CfInkGhost">#B8AFA0</Color>
<Color x:Key="CfRust">#8B4513</Color>
<Color x:Key="CfRustSoft">#55A0522D</Color>
<Color x:Key="CfNavy">#2E4057</Color>
<Color x:Key="CfNavySoft">#222E4057</Color>
<Color x:Key="CfVerdant">#3D5A3E</Color>
<Color x:Key="CfVerdantSoft">#223D5A3E</Color>
<!-- Brush aliases: SolidColorBrush for each Color token (e.g. CfPaperBrush) -->
```
