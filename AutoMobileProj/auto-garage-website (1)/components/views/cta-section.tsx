import Link from 'next/link'
import { Button } from '@/components/ui/button'
import { Calendar, Phone, MessageCircle } from 'lucide-react'
import { contactInfo } from '@/lib/models/garage-data'

export function CTASection() {
  const whatsappUrl = `https://wa.me/${contactInfo.whatsapp}?text=Hi, I would like to book a service appointment.`

  return (
    <section className="py-16 lg:py-24 bg-primary">
      <div className="container mx-auto px-4">
        <div className="mx-auto max-w-3xl text-center">
          <h2 className="text-3xl font-bold tracking-tight text-primary-foreground sm:text-4xl text-balance">
            Ready to Get Your Car Serviced?
          </h2>
          <p className="mt-4 text-lg text-primary-foreground/80">
            Book your appointment today and experience the Khalsa Motors difference. Fast, reliable, and affordable service guaranteed.
          </p>
          
          <div className="mt-8 flex flex-col items-center justify-center gap-4 sm:flex-row">
            <Button 
              size="lg" 
              variant="secondary"
              asChild 
              className="gap-2 w-full sm:w-auto"
            >
              <Link href="/booking">
                <Calendar className="h-5 w-5" />
                Book Appointment
              </Link>
            </Button>
            <Button 
              size="lg" 
              variant="outline"
              asChild 
              className="gap-2 w-full sm:w-auto border-primary-foreground/30 text-primary-foreground hover:bg-primary-foreground/10 bg-transparent"
            >
              <a href={`tel:${contactInfo.phone}`}>
                <Phone className="h-5 w-5" />
                Call Us Now
              </a>
            </Button>
            <Button 
              size="lg" 
              variant="outline"
              asChild 
              className="gap-2 w-full sm:w-auto border-primary-foreground/30 text-primary-foreground hover:bg-primary-foreground/10 bg-transparent"
            >
              <a href={whatsappUrl} target="_blank" rel="noopener noreferrer">
                <MessageCircle className="h-5 w-5" />
                WhatsApp
              </a>
            </Button>
          </div>
        </div>
      </div>
    </section>
  )
}
