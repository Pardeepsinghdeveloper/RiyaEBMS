import type { Metadata } from 'next'
import { Header } from '@/components/views/header'
import { Footer } from '@/components/views/footer'
import { BookingForm } from '@/components/views/booking-form'
import { Card, CardContent } from '@/components/ui/card'
import { Phone, Clock, MapPin, CheckCircle } from 'lucide-react'
import { contactInfo } from '@/lib/models/garage-data'

export const metadata: Metadata = {
  title: 'Book an Appointment | Khalsa Motors',
  description: 'Schedule your auto repair or maintenance appointment online. Easy booking, flexible scheduling, and quality service guaranteed.'
}

export default function BookingPage() {
  return (
    <div className="flex min-h-screen flex-col">
      <Header />
      <main className="flex-1">
        {/* Hero Section */}
        <section className="bg-secondary py-16 lg:py-20">
          <div className="container mx-auto px-4">
            <div className="mx-auto max-w-3xl text-center">
              <h1 className="text-4xl font-bold tracking-tight text-secondary-foreground sm:text-5xl text-balance">
                Book Your Appointment
              </h1>
              <p className="mt-6 text-lg text-secondary-foreground/80">
                Schedule your service online and we'll confirm your appointment within 24 hours. Same-day appointments available for urgent repairs.
              </p>
            </div>
          </div>
        </section>

        {/* Booking Section */}
        <section className="py-16 lg:py-24 bg-background">
          <div className="container mx-auto px-4">
            <div className="grid gap-12 lg:grid-cols-3">
              {/* Booking Form */}
              <div className="lg:col-span-2">
                <BookingForm />
              </div>

              {/* Sidebar */}
              <div className="space-y-6">
                {/* Quick Contact */}
                <Card>
                  <CardContent className="pt-6">
                    <h3 className="text-lg font-semibold text-foreground mb-4">Need Immediate Help?</h3>
                    <div className="space-y-4">
                      <a 
                        href={`tel:${contactInfo.phone}`}
                        className="flex items-center gap-3 text-foreground hover:text-primary transition-colors"
                      >
                        <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-primary/10 text-primary">
                          <Phone className="h-5 w-5" />
                        </div>
                        <div>
                          <div className="font-medium">Call Us</div>
                          <div className="text-sm text-muted-foreground">{contactInfo.phone}</div>
                        </div>
                      </a>
                      <div className="flex items-center gap-3 text-foreground">
                        <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-primary/10 text-primary">
                          <Clock className="h-5 w-5" />
                        </div>
                        <div>
                          <div className="font-medium">Business Hours</div>
                          <div className="text-sm text-muted-foreground">{contactInfo.hours.weekdays}</div>
                        </div>
                      </div>
                      <div className="flex items-center gap-3 text-foreground">
                        <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-primary/10 text-primary">
                          <MapPin className="h-5 w-5" />
                        </div>
                        <div>
                          <div className="font-medium">Location</div>
                          <div className="text-sm text-muted-foreground">{contactInfo.address}</div>
                        </div>
                      </div>
                    </div>
                  </CardContent>
                </Card>

                {/* What to Expect */}
                <Card>
                  <CardContent className="pt-6">
                    <h3 className="text-lg font-semibold text-foreground mb-4">What to Expect</h3>
                    <ul className="space-y-3">
                      {[
                        'Confirmation call within 24 hours',
                        'Reminder text before your appointment',
                        'Free courtesy inspection',
                        'Detailed estimate before work begins',
                        'Quality parts with warranty'
                      ].map((item, index) => (
                        <li key={index} className="flex items-start gap-2 text-muted-foreground">
                          <CheckCircle className="h-5 w-5 text-primary shrink-0 mt-0.5" />
                          <span>{item}</span>
                        </li>
                      ))}
                    </ul>
                  </CardContent>
                </Card>

                {/* Emergency Banner */}
                <Card className="bg-primary text-primary-foreground">
                  <CardContent className="pt-6">
                    <h3 className="text-lg font-semibold mb-2">Emergency Service</h3>
                    <p className="text-primary-foreground/80 text-sm mb-4">
                      Stuck on the road? Our 24/7 emergency roadside assistance is just a call away.
                    </p>
                    <a 
                      href={`tel:${contactInfo.phone}`}
                      className="inline-flex items-center gap-2 text-sm font-medium underline underline-offset-4 hover:no-underline"
                    >
                      <Phone className="h-4 w-4" />
                      Call Emergency Line
                    </a>
                  </CardContent>
                </Card>
              </div>
            </div>
          </div>
        </section>
      </main>
      <Footer />
    </div>
  )
}
