This document outlines the UI/UX design guidelines for the Nano Kids SaaS landing page. These guidelines are derived directly from the brand logo to ensure visual consistency, accessibility, and a modern, child-friendly aesthetic.🎨 Nano Kids UI Design System (v1.0)Target Audience: Parents & Nursery AdministratorsVibe: Trustworthy, Playful, Organized, Soft.1. Color PaletteThe palette is soft and pastel-based to reflect the nursery environment, but grounded with strong neutrals for readability.Primary Colors (Brand)Use these for main actions, headers, and brand identity.Color NameHex CodeTailwind ClassUsageNano Blue#7DA7D9bg-blue-400Primary buttons, active states, main headers.Growth Green#88C999bg-green-400Success states, features related to growth/health, icons.Sunshine Yellow#F2C94Cbg-yellow-400CTAs (Call to Action), highlights, "New" badges.Neutrals (Structure)Color NameHex CodeTailwind ClassUsageCharcoal#2D3748text-gray-800Main body text (Never use pure black #000).Soft Gray#718096text-gray-600Subtitles, helper text.Cloud White#F7FAFCbg-gray-50Page backgrounds (alternating sections).Pure White#FFFFFFbg-whiteCard backgrounds, Navbar.2. TypographyWe use a combination of a Rounded Sans-Serif (matching the logo) for headings and a clean Sans-Serif for readability in body text.Font FamiliesHeadings: Quicksand or Nunito (Google Fonts).Why: Matches the rounded, friendly curves of the "Nano Kids" logo text.Weights: Bold (700), ExtraBold (800).Body: Inter or Open Sans.Why: High legibility for long descriptions and features.Weights: Regular (400), Medium (500).Type ScaleH1 (Hero Title): 48px / 60px line-height (Mobile: 36px) — Nunito BoldH2 (Section Headers): 36px / 44px line-height — Nunito BoldH3 (Card Titles): 24px / 32px line-height — Nunito SemiBoldBody Text: 16px / 1.6 line-height — Inter RegularButton Text: 16px — Nunito Bold (Uppercase or Capitalize)3. Shape & Layout (The "Toy Block" Aesthetic)Since the logo features a block and rounded letters, the UI should avoid sharp 90-degree angles.Border RadiusButtons: 50px (Pill shape) or 12px (Soft rounded).Cards/Containers: 20px (Generous rounding).Inputs: 12px.Spacing (Grid)Use an 8pt grid system. All margins and paddings should be multiples of 8 (8, 16, 24, 32, 48, 64).Section Padding: Minimum 80px top/bottom to allow the design to "breathe."Shadows (Elevation)Avoid harsh black shadows. Use soft, colored shadows to keep it "airy."Card Shadow: 0 10px 15px -3px rgba(125, 167, 217, 0.15) (Blue-tinted shadow).Hover State: Lift element transform: translateY(-4px) and increase shadow opacity.4. Component ImplementationA. ButtonsPrimary CTA (Get Started)CSS.btn-primary {
  background-color: #F2C94C; /* Yellow pops on Blue/White */
  color: #2D3748; /* Dark text for contrast on yellow */
  border-radius: 50px;
  font-family: 'Nunito', sans-serif;
  font-weight: 800;
  padding: 12px 32px;
  transition: all 0.3s ease;
}
.btn-primary:hover {
  background-color: #E6B72E;
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(242, 201, 76, 0.4);
}
Secondary Button (Learn More)CSS.btn-secondary {
  background-color: transparent;
  border: 2px solid #7DA7D9;
  color: #7DA7D9;
  border-radius: 50px;
  font-family: 'Nunito', sans-serif;
  font-weight: 700;
  padding: 12px 32px;
}
B. Feature CardsCards should look like "blocks."Background: White.Border: None (use shadow) OR 1px solid #E2E8F0.Icon: Place icons inside a colored circle (Soft Blue or Soft Green bg) at the top left.C. NavbarLogo: Left aligned.Links: Inter Medium, Dark Gray. Hover turns them Nano Blue.Action: "Login" (Text Link) and "Get Demo" (Pill Button).5. Iconography & ImageryIcons: Use "rounded" icon sets (e.g., Heroicons Rounded or Phosphor Icons). Avoid sharp edges.Photography:Show happy children playing or teachers using tablets.Overlay: If placing text over images, use a gradient overlay of Nano Blue at 80% opacity.Graphics: Use abstract blobs or organic shapes in the background (using the brand colors at 10% opacity) to break up the rigid grid.6. Accessibility Checklist (Dev Handoff)Contrast: Ensure text on the #F2C94C (Yellow) buttons is dark (#2D3748), not white, to pass WCAG AA standards.Focus States: All interactive elements must have a visible focus ring (use #7DA7D9 with an offset).Alt Text: All images of children must have descriptive alt text.🚀 Developer Quick StartInstall Fonts: Add Nunito and Inter via Google Fonts.Set Variables: Configure your tailwind.config.js or CSS :root with the hex codes above.Global CSS: Apply border-radius: 20px as a standard for layout containers.


This addition expands the Nano Kids UI Design System to include a specific section for Subscription Plans. It maintains the "Toy Block" aesthetic and utilizes the established color palette to guide user choice.

7. Subscription Plans UI (Pricing Section)
Goal: Make pricing transparent, friendly, and easy to compare. Avoid "scary" corporate tables; use "Plan Blocks" instead.

A. The "Plan Blocks" (Card Design)
Pricing cards should look like stackable building blocks.

Container: bg-white, rounded-[30px] (Extra rounded), border-2 border-transparent (Default).

Hover State: Scale up 1.05, add border color matching the plan theme.

Shadow: shadow-xl with a colored tint based on the plan (e.g., green tint for the Basic plan).

C. UI Components for Pricing
1. The "Monthly / Yearly" Toggle Place this above the cards. It must look like a physical sliding switch.

CSS

.toggle-container {
  background-color: #F7FAFC; /* Cloud White */
  border-radius: 50px;
  padding: 4px;
  display: inline-flex;
  border: 1px solid #E2E8F0;
}
.toggle-active {
  background-color: #7DA7D9; /* Nano Blue */
  color: white;
  border-radius: 50px;
  font-weight: 700;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}
2. Feature List Icons Do not use standard checkmarks. Use Rounded Checks inside a colored circle.

Icon: fa-check or heroicon-check-circle.

Color: Match the plan's Theme Color (Green checks for Seed, Blue for Sprout).

Unavailable features: Do not use a red "X". Use a light gray dash - or dim the text opacity to 0.4.

3. "Choose Plan" Buttons

Seed Plan: Outline Button (border-green-400 text-green-500).

Sprout Plan: Solid Button (bg-blue-400 text-white shadow-lg shadow-blue-200).

Bloom Plan: Solid Button (bg-yellow-400 text-gray-800).
