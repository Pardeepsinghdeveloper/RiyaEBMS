import type { Metadata } from 'next'
import Link from 'next/link'
import { Header } from '@/components/views/header'
import { Footer } from '@/components/views/footer'
import { ServicesGrid } from '@/components/views/services-grid'
import { CTASection } from '@/components/views/cta-section'
import { Button } from '@/components/ui/button'
import { Calendar, Phone, CheckCircle } from 'lucide-react'

export const metadata: Metadata = {
  title: 'Our Services | Khalsa Motors',
  description: 'Comprehensive auto repair and maintenance services including engine diagnostics, oil change, brake service, AC repair, wheel alignment, and more.'
}

export default function ServicesPage() {
  return (
    <div className="flex min-h-screen flex-col">
      <Header />
      <main className="flex-1">
        {/* Hero Section */}
        <section className="bg-secondary py-16 lg:py-24">
          <div className="container mx-auto px-4">
            <div className="mx-auto max-w-3xl text-center">
              <h1 className="text-4xl font-bold tracking-tight text-secondary-foreground sm:text-5xl text-balance">
                Our Services
              </h1>
              <p className="mt-6 text-lg text-secondary-foreground/80">
                From routine maintenance to complex repairs, we offer comprehensive automotive services to keep your vehicle running at its best.
              </p>
              <div className="mt-8 flex flex-col items-center justify-center gap-4 sm:flex-row">
                <Button size="lg" asChild>
                  <Link href="/booking">
                    <Calendar className="mr-2 h-5 w-5" />
                    Book Service
                  </Link>
                </Button>
                <Button size="lg" variant="outline" asChild className="border-secondary-foreground/30 text-secondary-foreground hover:bg-secondary-foreground/10 bg-transparent">
                  <a href="tel:+15551234567">
                    <Phone className="mr-2 h-5 w-5" />
                    Call for Quote
                  </a>
                </Button>
              </div>
            </div>
          </div>
        </section>

        {/* All Services */}
        <ServicesGrid 
          showAll 
          title="Complete Auto Care Services"
          description="We offer a full range of automotive services to keep your vehicle safe and reliable"
        />

        {/* Service Process */}
        <section className="py-16 lg:py-24 bg-muted">
          <div className="container mx-auto px-4">
            <div className="mx-auto max-w-3xl text-center mb-12">
              <h2 className="text-3xl font-bold tracking-tight text-foreground sm:text-4xl">
                Our Service Process
              </h2>
              <p className="mt-4 text-lg text-muted-foreground">
                We make getting your car serviced easy and hassle-free
              </p>
            </div>
            <div className="grid gap-8 md:grid-cols-4 max-w-5xl mx-auto">
              {[
                { step: '1', title: 'Book', description: 'Schedule online or call us to book your appointment' },
                { step: '2', title: 'Diagnose', description: 'We inspect your vehicle and explain what needs to be done' },
                { step: '3', title: 'Approve', description: 'You approve the work and we provide a clear estimate' },
                { step: '4', title: 'Complete', description: 'We complete the repair and you drive away happy' }
              ].map((item, index) => (
                <div key={index} className="text-center">
                  <div className="mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-full bg-primary text-primary-foreground">
                    <span className="text-2xl font-bold">{item.step}</span>
                  </div>
                  <h3 className="text-lg font-semibold text-foreground mb-2">{item.title}</h3>
                  <p className="text-muted-foreground text-sm">{item.description}</p>
                </div>
              ))}
            </div>
          </div>
        </section>

        {/* What's Included */}
        <section className="py-16 lg:py-24 bg-background">
          <div className="container mx-auto px-4">
            <div className="grid gap-12 lg:grid-cols-2 lg:items-center">
              <div>
                <h2 className="text-3xl font-bold tracking-tight text-foreground sm:text-4xl mb-6">
                  What's Included With Every Service
                </h2>
                <p className="text-muted-foreground mb-6">
                  When you bring your vehicle to Khalsa Motors, you get more than just a repair. Every service includes:
                </p>
                <ul className="space-y-4">
                  {[
                    'Complimentary multi-point inspection',
                    'Detailed explanation of all work performed',
                    'Quality OEM or equivalent parts',
                    '12-month/12,000-mile warranty',
                    'Digital service records',
                    'Post-service follow-up call'
                  ].map((item, index) => (
                    <li key={index} className="flex items-center gap-3 text-foreground">
                      <CheckCircle className="h-5 w-5 text-primary shrink-0" />
                      <span>{item}</span>
                    </li>
                  ))}
                </ul>
              </div>
              <div className="relative">
                <div className="aspect-video rounded-2xl bg-muted flex items-center justify-center">
                  <div className="text-center">
                    <div className="mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-full bg-primary/20">
                      <CheckCircle className="h-8 w-8 text-primary" />
                    </div>
                    <p className="text-muted-foreground">Quality Service Guaranteed</p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </section>

        <CTASection />
      </main>
      <Footer />
    </div>
  )
}
