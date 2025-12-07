import AppLayout from '@/components/AppLayout';

export default function StudentsLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return <AppLayout>{children}</AppLayout>;
}
