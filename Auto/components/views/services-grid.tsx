import React from "react"
import Link from 'next/link'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { 
  Wrench, 
  Cpu, 
  Droplet, 
  CircleStop, 
  Snowflake, 
  CircleDot, 
  Battery, 
  ShieldCheck,
  ArrowRight
} from 'lucide-react'
import { services } from '@/lib/models/garage-data'

const iconMap: Record<string, React.ElementType> = {
  'wrench': Wrench,
  'cpu': Cpu,
  'droplet': Droplet,
  'circle-stop': CircleStop,
  'snowflake': Snowflake,
  'circle-dot': CircleDot,
  'battery': Battery,
  'shield-check': ShieldCheck
}

interface ServicesGridProps {
  showAll?: boolean
  title?: string
  description?: string
}

export function ServicesGrid({ 
  showAll = false, 
  title = "Our Services",
  description = "Comprehensive auto repair and maintenance services to keep your vehicle in top condition"
}: ServicesGridProps) {
  const displayedServices = showAll ? services : services.slice(0, 6)

  return (
    <section className="py-16 lg:py-24 bg-background">
      <div className="container mx-auto px-4">
        {/* Section Header */}
        <div className="mx-auto mb-12 max-w-2xl text-center">
          <h2 className="text-3xl font-bold tracking-tight text-foreground sm:text-4xl text-balance">
            {title}
          </h2>
          <p className="mt-4 text-lg text-muted-foreground text-pretty">
            {description}
          </p>
        </div>

        {/* Services Grid */}
        <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
          {displayedServices.map(service => {
            const IconComponent = iconMap[service.icon] || Wrench
            return (
              <Card key={service.id} className="group relative overflow-hidden transition-all hover:shadow-lg hover:border-primary/50">
                <CardHeader>
                  <div className="mb-2 flex h-12 w-12 items-center justify-center rounded-lg bg-primary/10 text-primary transition-colors group-hover:bg-primary group-hover:text-primary-foreground">
                    <IconComponent className="h-6 w-6" />
                  </div>
                  <CardTitle className="text-xl">{service.title}</CardTitle>
                </CardHeader>
                <CardContent>
                  <CardDescription className="text-base">
                    {service.description}
                  </CardDescription>
                </CardContent>
              </Card>
            )
          })}
        </div>

        {/* View All CTA */}
        {!showAll && (
          <div className="mt-12 text-center">
            <Button asChild variant="outline" size="lg" className="gap-2 bg-transparent">
              <Link href="/services">
                View All Services
                <ArrowRight className="h-4 w-4" />
              </Link>
            </Button>
          </div>
        )}
      </div>
    </section>
  )
}
