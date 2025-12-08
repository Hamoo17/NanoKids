# NanoKids Landing Page

Public-facing marketing website for NanoKids kindergarten management platform.

## Features

- 🎨 **Nano Kids Design System** - Follows brand guidelines with custom color palette
- 📱 **Fully Responsive** - Mobile-first design with Tailwind CSS
- ⚡ **Next.js 15** - Latest React framework with App Router
- 🎯 **Server Components** - Dynamic content fetched from API
- 🔥 **Tailwind CSS** - Utility-first CSS with custom theme
- 🎭 **shadcn/ui** - Beautiful, accessible components
- 📊 **Real-time Data** - Fetches plans and landing content from backend API

## Pages

- **Home** (`/`) - Hero, statistics, features, pricing, testimonials, FAQ, CTA

## Components

### Sections
- `Navbar` - Fixed navigation with mobile menu
- `HeroSection` - Hero with CTAs and trust badges
- `StatisticsSection` - Key metrics display
- `FeaturesSection` - Feature cards with icons
- `PricingSection` - Subscription plans from API
- `TestimonialsSection` - Customer testimonials
- `FaqSection` - Accordion FAQ
- `CtaSection` - Final call-to-action
- `Footer` - Footer with links and social media

### UI Components
- `Accordion` - shadcn/ui accordion for FAQs

## Design System

### Colors (from Nano Kids Brand Guidelines)
- **Nano Blue** (#7DA7D9) - Primary buttons, headers
- **Growth Green** (#88C999) - Success states, features
- **Sunshine Yellow** (#F2C94C) - CTAs, highlights
- **Charcoal** (#2D3748) - Body text
- **Soft Gray** (#718096) - Subtitles
- **Cloud White** (#F7FAFC) - Backgrounds

### Typography
- **Headings**: Nunito (Bold, ExtraBold)
- **Body**: Inter (Regular, Medium)

### Custom Classes
- `.btn-primary` - Pill-shaped primary button (yellow)
- `.btn-secondary` - Outlined secondary button (blue)
- `.card-block` - Rounded card with hover effect
- `.section-padding` - Consistent section spacing

## Development

```bash
# Install dependencies
pnpm install

# Run development server (port 3000)
pnpm dev:landing

# Build for production
pnpm build:landing
```

## Environment Variables

Create `.env.local`:

```
NEXT_PUBLIC_API_URL=http://localhost:5072
```

## API Integration

The landing page fetches data from the NanoKids API:

- **Landing Content**: `/api/landing` (public, no auth)
- **Plans**: `/api/plans` (public, no auth)

All API calls are made server-side using Next.js Server Components for optimal SEO and performance.

## Project Structure

```
src/
├── app/
│   ├── layout.tsx          # Root layout with metadata
│   └── page.tsx            # Home page
├── components/
│   ├── Navbar.tsx
│   ├── HeroSection.tsx
│   ├── StatisticsSection.tsx
│   ├── FeaturesSection.tsx
│   ├── PricingSection.tsx
│   ├── TestimonialsSection.tsx
│   ├── FaqSection.tsx
│   ├── CtaSection.tsx
│   ├── Footer.tsx
│   └── ui/
│       └── accordion.tsx   # shadcn/ui component
├── lib/
│   ├── utils.ts            # Utility functions
│   └── api.ts              # API client helpers
└── styles/
    └── globals.css         # Global styles + design system
```

## Deployment

The landing page is a standard Next.js app and can be deployed to:

- Vercel (recommended)
- Netlify
- AWS Amplify
- Any Node.js hosting

Build output: `.next/`

## SEO

- Server-side rendering for all content
- Dynamic metadata from landing page SEO settings
- Open Graph tags for social sharing
- Semantic HTML structure
- Fast page load times

## License

Proprietary - NanoKids SaaS Platform
