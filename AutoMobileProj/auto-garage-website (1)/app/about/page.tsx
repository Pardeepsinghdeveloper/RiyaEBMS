import type { Metadata } from 'next'
import { Header } from '@/components/views/header'
import { Footer } from '@/components/views/footer'
import { CTASection } from '@/components/views/cta-section'
import { Card, CardContent } from '@/components/ui/card'
import { CheckCircle, Award, Users, Wrench } from 'lucide-react'
import { teamMembers } from '@/lib/models/garage-data'

export const metadata: Metadata = {
  title: 'About Us | Khalsa Motors',
  description: 'Learn about Khalsa Motors - our history, experienced team, and commitment to quality auto repair services.'
}

export default function AboutPage() {
  return (
    <div className="flex min-h-screen flex-col">
      <Header />
      <main className="flex-1">
        {/* Hero Section */}
        <section className="bg-secondary py-16 lg:py-24">
          <div className="container mx-auto px-4">
            <div className="mx-auto max-w-3xl text-center">
              <h1 className="text-4xl font-bold tracking-tight text-secondary-foreground sm:text-5xl text-balance">
                About Khalsa Motors
              </h1>
              <p className="mt-6 text-lg text-secondary-foreground/80">
                Your trusted partner in automotive care since 1995. We've been serving our community with honest, reliable auto repair services for over 25 years.
              </p>
            </div>
          </div>
        </section>

        {/* Our Story */}
        <section className="py-16 lg:py-24 bg-background">
          <div className="container mx-auto px-4">
            <div className="grid gap-12 lg:grid-cols-2 lg:items-center">
              <div>
                <h2 className="text-3xl font-bold tracking-tight text-foreground sm:text-4xl mb-6">
                  Our Story
                </h2>
                <div className="space-y-4 text-muted-foreground">
                  <p>
                    Khalsa Motors was founded in 1995 with a vision to create an auto repair shop that puts customers first. What started as a small two-bay garage has grown into a full-service automotive center, but our commitment to quality and honesty has never changed.
                  </p>
                  <p>
                    Over the years, we've built our reputation one satisfied customer at a time. We believe that trust is earned through transparency, fair pricing, and exceptional workmanship. That's why we take the time to explain every repair, show you what needs to be done, and never recommend unnecessary services.
                  </p>
                  <p>
                    Today, our team of certified technicians continues the tradition of excellence that Robert started nearly three decades ago. We've invested in the latest diagnostic equipment and training to ensure we can handle any repair, from routine maintenance to complex engine work.
                  </p>
                </div>
              </div>
              <div className="relative">
                <div className="aspect-square rounded-2xl bg-muted flex items-center justify-center">
                  <div className="text-center">
                    <div className="mx-auto mb-4 flex h-24 w-24 items-center justify-center rounded-full bg-primary/20">
                      <span className="text-5xl font-bold text-primary">25+</span>
                    </div>
                    <p className="text-xl font-semibold text-foreground">Years of Service</p>
                    <p className="text-muted-foreground">Serving our community since 1995</p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </section>

        {/* Mission & Values */}
        <section className="py-16 lg:py-24 bg-muted">
          <div className="container mx-auto px-4">
            <div className="mx-auto max-w-3xl text-center mb-12">
              <h2 className="text-3xl font-bold tracking-tight text-foreground sm:text-4xl">
                Our Mission & Values
              </h2>
            </div>
            <div className="grid gap-6 md:grid-cols-3">
              <Card>
                <CardContent className="pt-6">
                  <div className="flex h-12 w-12 items-center justify-center rounded-lg bg-primary/10 text-primary mb-4">
                    <CheckCircle className="h-6 w-6" />
                  </div>
                  <h3 className="text-xl font-semibold text-foreground mb-2">Honesty</h3>
                  <p className="text-muted-foreground">
                    We believe in transparent communication. We'll always explain what needs to be done and why, with no hidden fees or surprise charges.
                  </p>
                </CardContent>
              </Card>
              <Card>
                <CardContent className="pt-6">
                  <div className="flex h-12 w-12 items-center justify-center rounded-lg bg-primary/10 text-primary mb-4">
                    <Award className="h-6 w-6" />
                  </div>
                  <h3 className="text-xl font-semibold text-foreground mb-2">Quality</h3>
                  <p className="text-muted-foreground">
                    We use only quality parts and employ certified technicians. Every repair is done right the first time, backed by our warranty.
                  </p>
                </CardContent>
              </Card>
              <Card>
                <CardContent className="pt-6">
                  <div className="flex h-12 w-12 items-center justify-center rounded-lg bg-primary/10 text-primary mb-4">
                    <Users className="h-6 w-6" />
                  </div>
                  <h3 className="text-xl font-semibold text-foreground mb-2">Customer First</h3>
                  <p className="text-muted-foreground">
                    Your satisfaction is our priority. We treat every vehicle as if it were our own and every customer like family.
                  </p>
                </CardContent>
              </Card>
            </div>
          </div>
        </section>

        {/* Our Team */}
        <section className="py-16 lg:py-24 bg-background">
          <div className="container mx-auto px-4">
            <div className="mx-auto max-w-3xl text-center mb-12">
              <h2 className="text-3xl font-bold tracking-tight text-foreground sm:text-4xl">
                Meet Our Team
              </h2>
              <p className="mt-4 text-lg text-muted-foreground">
                Our certified technicians bring decades of combined experience to every job
              </p>
            </div>
            <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-3 max-w-4xl mx-auto">
              {teamMembers.map(member => (
                <Card key={member.id}>
                  <CardContent className="pt-6 text-center">
                    <div className="mx-auto mb-4 flex h-20 w-20 items-center justify-center rounded-full bg-primary text-primary-foreground">
                      <span className="text-2xl font-bold">
                        {member.name.split(' ').map(n => n[0]).join('')}
                      </span>
                    </div>
                    <h3 className="text-lg font-semibold text-foreground">{member.name}</h3>
                    <p className="text-primary font-medium">{member.role}</p>
                    <p className="text-sm text-muted-foreground mt-1">{member.experience}</p>
                  </CardContent>
                </Card>
              ))}
            </div>
          </div>
        </section>

        {/* Certifications */}
        <section className="py-16 lg:py-24 bg-muted">
          <div className="container mx-auto px-4">
            <div className="mx-auto max-w-3xl text-center mb-12">
              <h2 className="text-3xl font-bold tracking-tight text-foreground sm:text-4xl">
                Certifications & Expertise
              </h2>
            </div>
            <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4 max-w-4xl mx-auto">
              {[
                'ASE Certified',
                'Factory Trained',
                'EPA Certified',
                'State Inspection Licensed'
              ].map((cert, index) => (
                <div key={index} className="flex items-center gap-3 bg-background rounded-lg p-4">
                  <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-primary/10 text-primary">
                    <Wrench className="h-5 w-5" />
                  </div>
                  <span className="font-medium text-foreground">{cert}</span>
                </div>
              ))}
            </div>
          </div>
        </section>

        <CTASection />
      </main>
      <Footer />
    </div>
  )
}
