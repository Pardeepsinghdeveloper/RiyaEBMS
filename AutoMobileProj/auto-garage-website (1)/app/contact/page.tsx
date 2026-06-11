import type { Metadata } from 'next'
import { Header } from '@/components/views/header'
import { Footer } from '@/components/views/footer'
import { ContactForm } from '@/components/views/contact-form'
import { ContactInfoCard } from '@/components/views/contact-info-card'
import { MapEmbed } from '@/components/views/map-embed'

export const metadata: Metadata = {
  title: 'Contact Us | Khalsa Motors',
  description: 'Get in touch with Khalsa Motors. Call us, send a message, or visit our location for all your auto repair needs.'
}

export default function ContactPage() {
  return (
    <div className="flex min-h-screen flex-col">
      <Header />
      <main className="flex-1">
        {/* Hero Section */}
        <section className="bg-secondary py-16 lg:py-20">
          <div className="container mx-auto px-4">
            <div className="mx-auto max-w-3xl text-center">
              <h1 className="text-4xl font-bold tracking-tight text-secondary-foreground sm:text-5xl text-balance">
                Contact Us
              </h1>
              <p className="mt-6 text-lg text-secondary-foreground/80">
                Have a question or need to schedule a service? We're here to help. Reach out to us via phone, email, or visit us at our location.
              </p>
            </div>
          </div>
        </section>

        {/* Contact Section */}
        <section className="py-16 lg:py-24 bg-background">
          <div className="container mx-auto px-4">
            <div className="grid gap-12 lg:grid-cols-2">
              {/* Contact Form */}
              <ContactForm />
              
              {/* Contact Info */}
              <ContactInfoCard />
            </div>
          </div>
        </section>

        {/* Map Section */}
        <section className="py-16 lg:py-24 bg-muted">
          <div className="container mx-auto px-4">
            <div className="mx-auto max-w-3xl text-center mb-12">
              <h2 className="text-3xl font-bold tracking-tight text-foreground sm:text-4xl">
                Find Us
              </h2>
              <p className="mt-4 text-lg text-muted-foreground">
                Conveniently located with easy access and ample parking
              </p>
            </div>
            <div className="max-w-5xl mx-auto">
              <MapEmbed />
            </div>
          </div>
        </section>
      </main>
      <Footer />
    </div>
  )
}
