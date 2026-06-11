// Model: Data and business logic for the Auto Garage

export interface Service {
  id: string
  title: string
  description: string
  icon: string
}

export interface Testimonial {
  id: string
  name: string
  rating: number
  comment: string
  vehicle: string
}

export interface TeamMember {
  id: string
  name: string
  role: string
  experience: string
}

export interface FAQ {
  id: string
  question: string
  answer: string
}

export interface BookingFormData {
  name: string
  email: string
  phone: string
  service: string
  date: string
  time: string
  vehicleInfo: string
  message: string
}

export interface ContactInfo {
  phone: string
  whatsapp: string
  email: string
  address: string
  hours: {
    weekdays: string
    saturday: string
    sunday: string
  }
  mapEmbedUrl: string
}

// Static data
export const services: Service[] = [
  {
    id: '1',
    title: 'Car Repair',
    description: 'Complete car repair services for all makes and models. From minor fixes to major overhauls.',
    icon: 'wrench'
  },
  {
    id: '2',
    title: 'Engine Diagnostics',
    description: 'Advanced computer diagnostics to identify engine problems quickly and accurately.',
    icon: 'cpu'
  },
  {
    id: '3',
    title: 'Oil Change',
    description: 'Regular oil changes with premium quality oils to keep your engine running smoothly.',
    icon: 'droplet'
  },
  {
    id: '4',
    title: 'Brake Service',
    description: 'Complete brake inspection, repair, and replacement services for your safety.',
    icon: 'circle-stop'
  },
  {
    id: '5',
    title: 'AC Repair',
    description: 'Air conditioning diagnosis, repair, and recharge to keep you cool on the road.',
    icon: 'snowflake'
  },
  {
    id: '6',
    title: 'Wheel Alignment',
    description: 'Precision wheel alignment to improve handling and extend tire life.',
    icon: 'circle-dot'
  },
  {
    id: '7',
    title: 'Battery Replacement',
    description: 'Battery testing and replacement with quality batteries backed by warranty.',
    icon: 'battery'
  },
  {
    id: '8',
    title: 'Insurance Claims',
    description: 'We assist with insurance claim documentation and repairs for accident damage.',
    icon: 'shield-check'
  }
]

export const testimonials: Testimonial[] = [
  {
    id: '1',
    name: 'Michael Johnson',
    rating: 5,
    comment: 'Excellent service! They diagnosed my engine problem quickly and fixed it at a fair price. Highly recommend!',
    vehicle: '2019 Toyota Camry'
  },
  {
    id: '2',
    name: 'Sarah Williams',
    rating: 5,
    comment: 'The team is professional and honest. They explained everything clearly and didn\'t try to upsell unnecessary services.',
    vehicle: '2021 Honda Civic'
  },
  {
    id: '3',
    name: 'David Chen',
    rating: 5,
    comment: 'Best garage in town! Quick turnaround time and quality work. My car runs like new after their service.',
    vehicle: '2018 BMW 3 Series'
  },
  {
    id: '4',
    name: 'Emily Rodriguez',
    rating: 5,
    comment: 'Very impressed with their brake service. Fair pricing and they completed the work same day!',
    vehicle: '2020 Ford Explorer'
  }
]

export const teamMembers: TeamMember[] = [
  {
    id: '1',
    name: 'Robert Martinez',
    role: 'Master Technician',
    experience: '20+ years experience'
  },
  {
    id: '2',
    name: 'James Thompson',
    role: 'Engine Specialist',
    experience: '15+ years experience'
  },
  {
    id: '3',
    name: 'Kevin Park',
    role: 'Diagnostics Expert',
    experience: '12+ years experience'
  }
]

export const whyChooseUs = [
  {
    id: '1',
    title: 'Experienced Technicians',
    description: 'Our certified mechanics have decades of combined experience working on all vehicle makes and models.'
  },
  {
    id: '2',
    title: 'Genuine Spare Parts',
    description: 'We use only OEM and high-quality aftermarket parts with full warranty coverage.'
  },
  {
    id: '3',
    title: 'Affordable Pricing',
    description: 'Competitive and transparent pricing with no hidden fees. We provide detailed estimates upfront.'
  },
  {
    id: '4',
    title: 'Quick Turnaround',
    description: 'We respect your time. Most services are completed same-day with minimal wait times.'
  },
  {
    id: '5',
    title: 'Customer Satisfaction',
    description: '100% satisfaction guarantee. We stand behind our work with comprehensive warranty coverage.'
  }
]

export const faqs: FAQ[] = [
  {
    id: '1',
    question: 'Do you work on all car brands?',
    answer: 'Yes, our technicians are trained to work on all major car brands including domestic, European, and Asian vehicles.'
  },
  {
    id: '2',
    question: 'How long does a typical service take?',
    answer: 'Service times vary depending on the work needed. Oil changes take about 30-45 minutes, while more complex repairs may take longer. We\'ll give you an accurate estimate when you book.'
  },
  {
    id: '3',
    question: 'Do you offer a warranty on repairs?',
    answer: 'Yes, we offer a 12-month/12,000-mile warranty on parts and labor for most repairs.'
  },
  {
    id: '4',
    question: 'Can I wait while my car is being serviced?',
    answer: 'Yes, we have a comfortable waiting area with WiFi, coffee, and TV for customers who prefer to wait.'
  },
  {
    id: '5',
    question: 'Do you provide towing services?',
    answer: 'Yes, we offer 24/7 emergency roadside assistance and towing services. Call our emergency hotline for immediate help.'
  }
]

export const contactInfo: ContactInfo = {
  phone: '+1 (555) 123-4567',
  whatsapp: '+15551234567',
  email: 'service@autoprogarage.com',
  address: '123 Auto Service Drive, Mechanicsville, CA 90210',
  hours: {
    weekdays: 'Monday - Friday: 8:00 AM - 6:00 PM',
    saturday: 'Saturday: 9:00 AM - 4:00 PM',
    sunday: 'Sunday: Closed'
  },
  mapEmbedUrl: 'https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3153.0977926998286!2d-122.41941708468172!3d37.77492977975892!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x8085809c6c8f4459%3A0xb10ed6d9b5050fa5!2sSan%20Francisco%2C%20CA!5e0!3m2!1sen!2sus!4v1635959481000!5m2!1sen!2sus'
}
