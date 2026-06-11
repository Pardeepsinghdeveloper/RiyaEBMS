import Link from 'next/link'
import { Button } from '@/components/ui/button'
import { Phone, Calendar, ChevronRight } from 'lucide-react'

export function HeroSection() {
  return (
    <section className="relative overflow-hidden bg-secondary">
      {/* Background Pattern */}
      <div className="absolute inset-0 opacity-10">
        <div className="absolute inset-0 bg-[linear-gradient(45deg,transparent_25%,rgba(255,255,255,0.05)_25%,rgba(255,255,255,0.05)_50%,transparent_50%,transparent_75%,rgba(255,255,255,0.05)_75%)] bg-[length:60px_60px]" />
      </div>
      
      <div className="container relative mx-auto px-4 py-20 lg:py-32">
        <div className="grid gap-12 lg:grid-cols-2 lg:items-center">
          {/* Content */}
          <div className="flex flex-col gap-6">
            <div className="inline-flex items-center gap-2 rounded-full bg-primary/10 px-4 py-2 text-sm text-primary w-fit">
              <span className="h-2 w-2 rounded-full bg-primary animate-pulse" />
              Trusted Auto Repair Since 1995
            </div>
            
            <h1 className="text-4xl font-bold tracking-tight text-secondary-foreground sm:text-5xl lg:text-6xl text-balance">
              Reliable Car Repair & Maintenance
            </h1>
            
            <p className="text-lg text-secondary-foreground/80 max-w-xl text-pretty">
              Expert mechanics, genuine parts, and affordable pricing. We keep your vehicle running smoothly with professional care and honest service.
            </p>
            
            <div className="flex flex-col gap-4 sm:flex-row">
              <Button size="lg" asChild className="gap-2">
                <Link href="/booking">
                  <Calendar className="h-5 w-5" />
                  Book Service
                  <ChevronRight className="h-4 w-4" />
                </Link>
              </Button>
              <Button size="lg" variant="outline" asChild className="gap-2 border-secondary-foreground/30 text-secondary-foreground hover:bg-secondary-foreground/10 bg-transparent">
                <a href="tel:+15551234567">
                  <Phone className="h-5 w-5" />
                  Call Now
                </a>
              </Button>
            </div>
            
            {/* Trust Badges */}
            <div className="flex flex-wrap items-center gap-6 pt-4">
              <div className="flex flex-col">
                <span className="text-3xl font-bold text-primary">25+</span>
                <span className="text-sm text-secondary-foreground/70">Years Experience</span>
              </div>
              <div className="h-12 w-px bg-secondary-foreground/20" />
              <div className="flex flex-col">
                <span className="text-3xl font-bold text-primary">10K+</span>
                <span className="text-sm text-secondary-foreground/70">Happy Customers</span>
              </div>
              <div className="h-12 w-px bg-secondary-foreground/20" />
              <div className="flex flex-col">
                <span className="text-3xl font-bold text-primary">100%</span>
                <span className="text-sm text-secondary-foreground/70">Satisfaction</span>
              </div>
            </div>
          </div>
          
          {/* Image Placeholder */}
          <div className="relative hidden lg:block">
            <div className="relative aspect-square overflow-hidden rounded-2xl bg-secondary-foreground/10">
              <div className="absolute inset-0 flex items-center justify-center">
                <div className="text-center">
                  <div className="mx-auto mb-4 flex h-20 w-20 items-center justify-center rounded-full bg-primary/20">
                    <span className="text-4xl font-bold text-primary">A</span>
                  </div>
                  <p className="text-secondary-foreground/60">AutoPro Garage</p>
                </div>
              </div>
              {/* Decorative Elements */}
              <div className="absolute -bottom-6 -right-6 h-32 w-32 rounded-full bg-primary/20 blur-3xl" />
              <div className="absolute -top-6 -left-6 h-24 w-24 rounded-full bg-primary/10 blur-2xl" />
            </div>
          </div>
        </div>
      </div>
      
      {/* Emergency Banner */}
      <div className="bg-primary py-3">
        <div className="container mx-auto px-4">
          <div className="flex flex-col items-center justify-center gap-2 text-center sm:flex-row sm:gap-4">
            <span className="text-sm font-medium text-primary-foreground">
              24/7 Emergency Roadside Assistance Available
            </span>
            <a 
              href="tel:+15551234567" 
              className="text-sm font-bold text-primary-foreground underline underline-offset-4 hover:no-underline"
            >
              Call +1 (555) 123-4567
            </a>
          </div>
        </div>
      </div>
    </section>
  )
}
