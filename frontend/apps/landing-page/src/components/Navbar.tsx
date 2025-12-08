'use client';

import { useState } from 'react';
import Link from 'next/link';
import Image from 'next/image';
import { Menu, X } from 'lucide-react';

export function Navbar() {
  const [isOpen, setIsOpen] = useState(false);

  return (
    <nav className="fixed top-0 left-0 right-0 z-50 bg-white/95 backdrop-blur-sm border-b border-gray-200">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex justify-between items-center h-16 sm:h-20">
          {/* Logo */}
          <Link href="/" className="flex items-center space-x-2">
            <Image 
              src="/Logo_Icon_Only.png" 
              alt="NanoKids Icon" 
              width={40} 
              height={40} 
              className="w-10 h-10"
            />
            <Image 
              src="/Logo_Text_Only.png" 
              alt="NanoKids" 
              width={120} 
              height={32} 
              className="h-8 w-auto hidden sm:block"
            />
          </Link>

          {/* Desktop Navigation */}
          <div className="hidden md:flex items-center space-x-8">
            <Link href="#features" className="text-gray-600 hover:text-blue-400 font-medium transition-colors">
              Features
            </Link>
            <Link href="#pricing" className="text-gray-600 hover:text-blue-400 font-medium transition-colors">
              Pricing
            </Link>
            <Link href="#testimonials" className="text-gray-600 hover:text-blue-400 font-medium transition-colors">
              Testimonials
            </Link>
            <Link href="#faq" className="text-gray-600 hover:text-blue-400 font-medium transition-colors">
              FAQ
            </Link>
            <Link href="/login" className="text-gray-600 hover:text-blue-400 font-medium transition-colors">
              Login
            </Link>
            <Link href="/signup" className="btn-primary">
              Get Started
            </Link>
          </div>

          {/* Mobile Menu Button */}
          <button
            onClick={() => setIsOpen(!isOpen)}
            className="md:hidden p-2 rounded-lg hover:bg-gray-100 transition-colors"
          >
            {isOpen ? <X className="w-6 h-6" /> : <Menu className="w-6 h-6" />}
          </button>
        </div>
      </div>

      {/* Mobile Menu */}
      {isOpen && (
        <div className="md:hidden bg-white border-t border-gray-200">
          <div className="px-4 py-6 space-y-4">
            <Link href="#features" className="block text-gray-600 hover:text-blue-400 font-medium" onClick={() => setIsOpen(false)}>
              Features
            </Link>
            <Link href="#pricing" className="block text-gray-600 hover:text-blue-400 font-medium" onClick={() => setIsOpen(false)}>
              Pricing
            </Link>
            <Link href="#testimonials" className="block text-gray-600 hover:text-blue-400 font-medium" onClick={() => setIsOpen(false)}>
              Testimonials
            </Link>
            <Link href="#faq" className="block text-gray-600 hover:text-blue-400 font-medium" onClick={() => setIsOpen(false)}>
              FAQ
            </Link>
            <Link href="/login" className="block text-gray-600 hover:text-blue-400 font-medium" onClick={() => setIsOpen(false)}>
              Login
            </Link>
            <Link href="/signup" className="btn-primary block text-center" onClick={() => setIsOpen(false)}>
              Get Started
            </Link>
          </div>
        </div>
      )}
    </nav>
  );
}
