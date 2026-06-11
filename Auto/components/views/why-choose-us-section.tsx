import React from "react"
import { 
  Users, 
  Package, 
  DollarSign, 
  Clock, 
  ThumbsUp,
  CheckCircle
} from 'lucide-react'
import { whyChooseUs } from '@/lib/models/garage-data'

const iconMap: Record<string, React.ElementType> = {
  '1': Users,
  '2': Package,
  '3': DollarSign,
  '4': Clock,
  '5': ThumbsUp
}

interface WhyChooseUsSectionProps {
  showExtended?: boolean
}

export function WhyChooseUsSection({ showExtended = false }: WhyChooseUsSectionProps) {
  return (
    <section className="py-16 lg:py-24 bg-background">
      <div className="container mx-auto px-4">
        {/* Section Header */}
        <div className="mx-auto mb-12 max-w-2xl text-center">
          <h2 className="text-3xl font-bold tracking-tight text-foreground sm:text-4xl text-balance">
            Why Choose AutoPro Garage?
          </h2>
          <p className="mt-4 text-lg text-muted-foreground">
            We're committed to providing the best auto service experience
          </p>
        </div>

        {/* Features Grid */}
        <div className="grid gap-8 md:grid-cols-2 lg:grid-cols-3">
          {whyChooseUs.map(item => {
            const IconComponent = iconMap[item.id] || CheckCircle
            return (
              <div key={item.id} className="flex gap-4">
                <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-primary/10 text-primary">
                  <IconComponent className="h-6 w-6" />
                </div>
                <div>
                  <h3 className="text-lg font-semibold text-foreground mb-2">
                    {item.title}
                  </h3>
                  <p className="text-muted-foreground">
                    {item.description}
                  </p>
                </div>
              </div>
            )
          })}
        </div>

        {showExtended && (
          <div className="mt-16 rounded-2xl bg-secondary p-8 md:p-12">
            <div className="grid gap-8 lg:grid-cols-2 lg:items-center">
              <div>
                <h3 className="text-2xl font-bold text-secondary-foreground mb-4">
                  Our Commitment to Quality
                </h3>
                <p className="text-secondary-foreground/80 mb-6">
                  At AutoPro Garage, we understand that your vehicle is more than just transportation—it's an essential part of your daily life. That's why we treat every car that comes through our doors with the care and attention it deserves.
                </p>
                <ul className="space-y-3">
                  {[
                    'ASE Certified Technicians',
                    'State-of-the-Art Diagnostic Equipment',
                    'Transparent Pricing with No Hidden Fees',
                    '12-Month/12,000-Mile Warranty',
                    'Clean and Comfortable Waiting Area'
                  ].map((item, index) => (
                    <li key={index} className="flex items-center gap-3 text-secondary-foreground">
                      <CheckCircle className="h-5 w-5 text-primary shrink-0" />
                      <span>{item}</span>
                    </li>
                  ))}
                </ul>
              </div>
              <div className="relative">
                <div className="aspect-video rounded-xl bg-secondary-foreground/10 flex items-center justify-center">
                  <div className="text-center">
                    <div className="mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-full bg-primary/20">
                      <ThumbsUp className="h-8 w-8 text-primary" />
                    </div>
                    <p className="text-secondary-foreground/60">Quality Service Guaranteed</p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        )}
      </div>
    </section>
  )
}
