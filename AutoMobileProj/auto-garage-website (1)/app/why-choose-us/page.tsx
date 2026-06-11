import type { Metadata } from 'next'
import { Header } from '@/components/views/header'
import { Footer } from '@/components/views/footer'
import { WhyChooseUsSection } from '@/components/views/why-choose-us-section'
import { TestimonialsSection } from '@/components/views/testimonials-section'
import { CTASection } from '@/components/views/cta-section'
import { Card, CardContent } from '@/components/ui/card'
import { Star } from 'lucide-react'

export const metadata: Metadata = {
  title: 'Why Choose Us | Khalsa Motors',
  description: 'Discover why thousands of customers trust Khalsa Motors for their auto repair needs. Experienced technicians, genuine parts, and satisfaction guaranteed.'
}

export default function WhyChooseUsPage() {
  return (
    <div className="flex min-h-screen flex-col">
      <Header />
      <main className="flex-1">
        {/* Hero Section */}
        <section className="bg-secondary py-16 lg:py-24">
          <div className="container mx-auto px-4">
            <div className="mx-auto max-w-3xl text-center">
              <h1 className="text-4xl font-bold tracking-tight text-secondary-foreground sm:text-5xl text-balance">
                Why Choose Khalsa Motors?
              </h1>
              <p className="mt-6 text-lg text-secondary-foreground/80">
                We've earned the trust of over 10,000 customers through honest service, quality workmanship, and a commitment to excellence.
              </p>
              
              {/* Stats */}
              <div className="mt-12 grid gap-8 sm:grid-cols-3">
                <div className="text-center">
                  <div className="text-4xl font-bold text-primary">25+</div>
                  <div className="text-secondary-foreground/70">Years Experience</div>
                </div>
                <div className="text-center">
                  <div className="text-4xl font-bold text-primary">10,000+</div>
                  <div className="text-secondary-foreground/70">Happy Customers</div>
                </div>
                <div className="text-center">
                  <div className="text-4xl font-bold text-primary">4.9</div>
                  <div className="flex items-center justify-center gap-1">
                    {Array.from({ length: 5 }).map((_, i) => (
                      <Star key={i} className="h-4 w-4 fill-primary text-primary" />
                    ))}
                  </div>
                  <div className="text-secondary-foreground/70">Average Rating</div>
                </div>
              </div>
            </div>
          </div>
        </section>

        {/* Extended Why Choose Us */}
        <WhyChooseUsSection showExtended />

        {/* Guarantees */}
        <section className="py-16 lg:py-24 bg-muted">
          <div className="container mx-auto px-4">
            <div className="mx-auto max-w-3xl text-center mb-12">
              <h2 className="text-3xl font-bold tracking-tight text-foreground sm:text-4xl">
                Our Guarantees
              </h2>
              <p className="mt-4 text-lg text-muted-foreground">
                We stand behind our work with industry-leading guarantees
              </p>
            </div>
            <div className="grid gap-6 md:grid-cols-3 max-w-4xl mx-auto">
              <Card className="text-center">
                <CardContent className="pt-6">
                  <div className="text-4xl font-bold text-primary mb-2">12 Months</div>
                  <h3 className="text-lg font-semibold text-foreground">Parts Warranty</h3>
                  <p className="text-muted-foreground mt-2">
                    All parts come with a 12-month warranty for your peace of mind
                  </p>
                </CardContent>
              </Card>
              <Card className="text-center">
                <CardContent className="pt-6">
                  <div className="text-4xl font-bold text-primary mb-2">12,000 Mi</div>
                  <h3 className="text-lg font-semibold text-foreground">Labor Warranty</h3>
                  <p className="text-muted-foreground mt-2">
                    Our workmanship is guaranteed for 12,000 miles
                  </p>
                </CardContent>
              </Card>
              <Card className="text-center">
                <CardContent className="pt-6">
                  <div className="text-4xl font-bold text-primary mb-2">100%</div>
                  <h3 className="text-lg font-semibold text-foreground">Satisfaction</h3>
                  <p className="text-muted-foreground mt-2">
                    Not happy? We'll make it right, guaranteed
                  </p>
                </CardContent>
              </Card>
            </div>
          </div>
        </section>

        {/* Testimonials */}
        <TestimonialsSection />

        <CTASection />
      </main>
      <Footer />
    </div>
  )
}
