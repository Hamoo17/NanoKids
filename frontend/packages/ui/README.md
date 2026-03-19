# NanoKids UI Package

Shared UI components for NanoKids applications.

## Installation

```bash
pnpm add @nanokids/ui
```

## Components

### Button

```tsx
import { Button } from '@nanokids/ui';

<Button variant="primary" size="lg" loading={isLoading}>
  Submit
</Button>

<Button variant="success">Success</Button>
<Button variant="warning">Warning</Button>
<Button variant="destructive">Delete</Button>
<Button variant="outline">Cancel</Button>
```

### Input

```tsx
import { Input } from '@nanokids/ui';

<Input 
  label="Email"
  type="email"
  placeholder="Enter your email"
  error={errors.email}
  required
/>

<Input variant="error" placeholder="Error state" />
<Input variant="success" placeholder="Success state" />
```

### Card

```tsx
import { Card, CardHeader, CardTitle, CardDescription, CardContent, CardFooter } from '@nanokids/ui';

<Card>
  <CardHeader>
    <CardTitle>Card Title</CardTitle>
    <CardDescription>Card description</CardDescription>
  </CardHeader>
  <CardContent>
    <p>Content here</p>
  </CardContent>
  <CardFooter>
    <Button>Action</Button>
  </CardFooter>
</Card>

<Card variant="primary">Primary themed card</Card>
<Card variant="danger">Danger themed card</Card>
```

### Dialog

```tsx
import { Dialog, DialogTrigger, DialogContent, DialogHeader, DialogTitle, DialogDescription, DialogFooter } from '@nanokids/ui';

<Dialog>
  <DialogTrigger>Open</DialogTrigger>
  <DialogContent>
    <DialogHeader>
      <DialogTitle>Dialog Title</DialogTitle>
      <DialogDescription>Description</DialogDescription>
    </DialogHeader>
    <DialogFooter>
      <Button>Save</Button>
    </DialogFooter>
  </DialogContent>
</Dialog>
```

### Badge

```tsx
import { Badge } from '@nanokids/ui';

<Badge>Default</Badge>
<Badge variant="secondary">Secondary</Badge>
<Badge variant="success">Active</Badge>
<Badge variant="warning">Pending</Badge>
<Badge variant="destructive">Error</Badge>
```

## Utils

```tsx
import { cn, formatDate, formatCurrency, truncateText, generateId } from '@nanokids/ui';

// Merge Tailwind classes
const className = cn('btn', 'btn-primary', { 'btn-lg': isLarge });

// Format date
const date = formatDate(new Date()); // "Jan 1, 2024"

// Format currency
const price = formatCurrency(99.99); // "$99.99"

// Truncate text
const short = truncateText('Long text here', 10); // "Long text..."

// Generate ID
const id = generateId(); // Random ID
```

## License

MIT
