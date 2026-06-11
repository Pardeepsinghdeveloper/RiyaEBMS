import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Button } from '@/components/ui/button'
import { Phone, Mail, MapPin, Clock, MessageCircle } from 'lucide-react'
import { contactInfo } from '@/lib/models/garage-data'

export function ContactInfoCard() {
  const whatsappUrl = `https://wa.me/${contactInfo.whatsapp}?text=Hi, I have a question about your services.`

  return (
    <Card className="w-full">
      <CardHeader>
        <CardTitle className="text-2xl">Contact Information</CardTitle>
      </CardHeader>
      <CardContent className="space-y-6">
        {/* Phone */}
        <div className="flex items-start gap-4">
          <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-primary/10 text-primary">
            <Phone className="h-5 w-5" />
          </div>
          <div>
            <h3 className="font-semibold text-foreground">Phone</h3>
            <a
              href={`tel:${contactInfo.phone}`}
              className="text-muted-foreground hover:text-primary transition-colors"
            >
              {contactInfo.phone}
            </a>
          </div>
        </div>

        {/* WhatsApp */}
        <div className="flex items-start gap-4">
          <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-green-500/10 text-green-600">
            <MessageCircle className="h-5 w-5" />
          </div>
          <div>
            <h3 className="font-semibold text-foreground">WhatsApp</h3>
            <a
              href={whatsappUrl}
              target="_blank"
              rel="noopener noreferrer"
              className="text-muted-foreground hover:text-green-600 transition-colors"
            >
              Chat with us
            </a>
          </div>
        </div>

        {/* Email */}
        <div className="flex items-start gap-4">
          <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-primary/10 text-primary">
            <Mail className="h-5 w-5" />
          </div>
          <div>
            <h3 className="font-semibold text-foreground">Email</h3>
            <a
              href={`mailto:${contactInfo.email}`}
              className="text-muted-foreground hover:text-primary transition-colors"
            >
              {contactInfo.email}
            </a>
          </div>
        </div>

        {/* Address */}
        <div className="flex items-start gap-4">
          <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-primary/10 text-primary">
            <MapPin className="h-5 w-5" />
          </div>
          <div>
            <h3 className="font-semibold text-foreground">Address</h3>
            <p className="text-muted-foreground">{contactInfo.address}</p>
          </div>
        </div>

        {/* Business Hours */}
        <div className="flex items-start gap-4">
          <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-primary/10 text-primary">
            <Clock className="h-5 w-5" />
          </div>
          <div>
            <h3 className="font-semibold text-foreground">Business Hours</h3>
            <div className="text-muted-foreground space-y-1">
              <p>{contactInfo.hours.weekdays}</p>
              <p>{contactInfo.hours.saturday}</p>
              <p>{contactInfo.hours.sunday}</p>
            </div>
          </div>
        </div>

        {/* Quick Actions */}
        <div className="pt-4 border-t flex flex-col gap-3">
          <Button asChild className="w-full">
            <a href={`tel:${contactInfo.phone}`}>
              <Phone className="mr-2 h-4 w-4" />
              Call Now
            </a>
          </Button>
          <Button variant="outline" asChild className="w-full bg-transparent">
            <a href={whatsappUrl} target="_blank" rel="noopener noreferrer">
              <MessageCircle className="mr-2 h-4 w-4" />
              WhatsApp Us
            </a>
          </Button>
        </div>
      </CardContent>
    </Card>
  )
}
