import type { Metadata } from "next";
import "../styles/globals.css";

export const metadata: Metadata = {
  title: "NanoKids - Modern Kindergarten Management Software",
  description: "Complete SaaS platform for kindergarten and nursery management. Streamline operations, engage parents, and enhance early education.",
  keywords: "kindergarten management, nursery software, childcare platform, early education, student management",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en">
      <body className="antialiased">
        {children}
      </body>
    </html>
  );
}
