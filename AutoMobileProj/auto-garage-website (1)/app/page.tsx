import { Header } from '@/components/views/header'
import { Footer } from '@/components/views/footer'
import { HeroSection } from '@/components/views/hero-section'
import { ServicesGrid } from '@/components/views/services-grid'
import { TestimonialsSection } from '@/components/views/testimonials-section'
import { WhyChooseUsSection } from '@/components/views/why-choose-us-section'
import { CTASection } from '@/components/views/cta-section'
import { FAQSection } from '@/components/views/faq-section'

export default function HomePage() {
  return (
    <div className="flex min-h-screen flex-col">
      <Header />
      <main className="flex-1">
        <HeroSection />
        <ServicesGrid />
        <WhyChooseUsSection />
        <TestimonialsSection />
        <FAQSection />
        <CTASection />
      </main>
      <Footer />
    </div>
  )
}
