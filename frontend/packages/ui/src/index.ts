// ========================================
// UI Package - Main Exports
// ========================================

// Utils
export { cn, formatDate, formatCurrency, truncateText, generateId } from './lib/utils';

// Components
export { Button, buttonVariants } from './components/Button';
export { Input, inputVariants } from './components/Input';
export { Card, CardHeader, CardFooter, CardTitle, CardDescription, CardContent } from './components/Card';
export {
  Dialog,
  DialogPortal,
  DialogOverlay,
  DialogClose,
  DialogTrigger,
  DialogContent,
  DialogHeader,
  DialogFooter,
  DialogTitle,
  DialogDescription,
} from './components/Dialog';
export { Badge, badgeVariants } from './components/Badge';

// Types
export type { ButtonProps } from './components/Button';
export type { InputProps } from './components/Input';
export type { BadgeProps } from './components/Badge';
