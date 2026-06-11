import Link from 'next/link'
import { Phone, Mail, MapPin, Clock, Facebook, Instagram, Twitter } from 'lucide-react'
import { contactInfo } from '@/lib/models/garage-data'

export function Footer() {
  return (
    <footer className="bg-secondary text-secondary-foreground">
      <div className="container mx-auto px-4 py-12">
        <div className="grid gap-8 md:grid-cols-2 lg:grid-cols-4">
          {/* Company Info */}
          <div className="flex flex-col gap-4">
            <div className="flex items-center gap-2">
              <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-primary">
                <span className="text-xl font-bold text-primary-foreground">A</span>
              </div>
              <div className="flex flex-col">
                <span className="text-lg font-bold leading-tight">AutoPro</span>
                <span className="text-xs text-secondary-foreground/70">Garage</span>
              </div>
            </div>
            <p className="text-sm text-secondary-foreground/80">
              Your trusted partner for all car repair and maintenance needs. Quality service, fair prices, and customer satisfaction guaranteed.
            </p>
            <div className="flex gap-4">
              <a href="#" aria-label="Facebook" className="text-secondary-foreground/70 hover:text-primary transition-colors">
                <Facebook className="h-5 w-5" />
              </a>
              <a href="#" aria-label="Instagram" className="text-secondary-foreground/70 hover:text-primary transition-colors">
                <Instagram className="h-5 w-5" />
              </a>
              <a href="#" aria-label="Twitter" className="text-secondary-foreground/70 hover:text-primary transition-colors">
                <Twitter className="h-5 w-5" />
              </a>
            </div>
          </div>

          {/* Quick Links */}
          <div className="flex flex-col gap-4">
            <h3 className="text-lg font-semibold">Quick Links</h3>
            <nav className="flex flex-col gap-2">
              <Link href="/" className="text-sm text-secondary-foreground/80 hover:text-primary transition-colors">Home</Link>
              <Link href="/about" className="text-sm text-secondary-foreground/80 hover:text-primary transition-colors">About Us</Link>
              <Link href="/services" className="text-sm text-secondary-foreground/80 hover:text-primary transition-colors">Services</Link>
              <Link href="/why-choose-us" className="text-sm text-secondary-foreground/80 hover:text-primary transition-colors">Why Choose Us</Link>
              <Link href="/booking" className="text-sm text-secondary-foreground/80 hover:text-primary transition-colors">Book Appointment</Link>
              <Link href="/contact" className="text-sm text-secondary-foreground/80 hover:text-primary transition-colors">Contact Us</Link>
            </nav>
          </div>

          {/* Services */}
          <div className="flex flex-col gap-4">
            <h3 className="text-lg font-semibold">Our Services</h3>
            <nav className="flex flex-col gap-2">
              <Link href="/services" className="text-sm text-secondary-foreground/80 hover:text-primary transition-colors">Car Repair</Link>
              <Link href="/services" className="text-sm text-secondary-foreground/80 hover:text-primary transition-colors">Engine Diagnostics</Link>
              <Link href="/services" className="text-sm text-secondary-foreground/80 hover:text-primary transition-colors">Oil Change</Link>
              <Link href="/services" className="text-sm text-secondary-foreground/80 hover:text-primary transition-colors">Brake Service</Link>
              <Link href="/services" className="text-sm text-secondary-foreground/80 hover:text-primary transition-colors">AC Repair</Link>
              <Link href="/services" className="text-sm text-secondary-foreground/80 hover:text-primary transition-colors">Wheel Alignment</Link>
            </nav>
          </div>

          {/* Contact Info */}
          <div className="flex flex-col gap-4">
            <h3 className="text-lg font-semibold">Contact Us</h3>
            <div className="flex flex-col gap-3">
              <a href={`tel:${contactInfo.phone}`} className="flex items-center gap-2 text-sm text-secondary-foreground/80 hover:text-primary transition-colors">
                <Phone className="h-4 w-4 shrink-0" />
                <span>{contactInfo.phone}</span>
              </a>
              <a href={`mailto:${contactInfo.email}`} className="flex items-center gap-2 text-sm text-secondary-foreground/80 hover:text-primary transition-colors">
                <Mail className="h-4 w-4 shrink-0" />
                <span>{contactInfo.email}</span>
              </a>
              <div className="flex items-start gap-2 text-sm text-secondary-foreground/80">
                <MapPin className="h-4 w-4 shrink-0 mt-0.5" />
                <span>{contactInfo.address}</span>
              </div>
              <div className="flex items-start gap-2 text-sm text-secondary-foreground/80">
                <Clock className="h-4 w-4 shrink-0 mt-0.5" />
                <div className="flex flex-col">
                  <span>{contactInfo.hours.weekdays}</span>
                  <span>{contactInfo.hours.saturday}</span>
                </div>
              </div>
            </div>
          </div>
        </div>

        {/* Bottom Bar */}
        <div className="mt-12 border-t border-secondary-foreground/20 pt-6">
          <div className="flex flex-col items-center justify-between gap-4 md:flex-row">
            <p className="text-sm text-secondary-foreground/60">
              &copy; {new Date().getFullYear()} AutoPro Garage. All rights reserved.
            </p>
            <div className="flex gap-6">
              <Link href="#" className="text-sm text-secondary-foreground/60 hover:text-primary transition-colors">Privacy Policy</Link>
              <Link href="#" className="text-sm text-secondary-foreground/60 hover:text-primary transition-colors">Terms of Service</Link>
            </div>
          </div>
        </div>
      </div>
    </footer>
  )
}
