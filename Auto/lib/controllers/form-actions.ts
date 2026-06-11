'use server'

// Controller: Server actions for form handling

import type { BookingFormData } from '@/lib/models/garage-data'

export interface FormState {
  success: boolean
  message: string
  errors?: Record<string, string>
}

export async function submitBooking(
  prevState: FormState,
  formData: FormData
): Promise<FormState> {
  // Extract form data
  const data: BookingFormData = {
    name: formData.get('name') as string,
    email: formData.get('email') as string,
    phone: formData.get('phone') as string,
    service: formData.get('service') as string,
    date: formData.get('date') as string,
    time: formData.get('time') as string,
    vehicleInfo: formData.get('vehicleInfo') as string,
    message: formData.get('message') as string
  }

  // Validation
  const errors: Record<string, string> = {}

  if (!data.name || data.name.trim().length < 2) {
    errors.name = 'Please enter a valid name'
  }

  if (!data.email || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(data.email)) {
    errors.email = 'Please enter a valid email address'
  }

  if (!data.phone || data.phone.trim().length < 10) {
    errors.phone = 'Please enter a valid phone number'
  }

  if (!data.service) {
    errors.service = 'Please select a service'
  }

  if (!data.date) {
    errors.date = 'Please select a date'
  }

  if (!data.time) {
    errors.time = 'Please select a time'
  }

  if (Object.keys(errors).length > 0) {
    return {
      success: false,
      message: 'Please fix the errors below',
      errors
    }
  }

  // Simulate processing delay
  await new Promise(resolve => setTimeout(resolve, 1000))

  // In production, you would:
  // - Save to database
  // - Send confirmation email
  // - Integrate with booking system

  console.log('Booking submitted:', data)

  return {
    success: true,
    message: 'Thank you! Your appointment has been booked. We will contact you shortly to confirm.'
  }
}

export async function submitContactForm(
  prevState: FormState,
  formData: FormData
): Promise<FormState> {
  const name = formData.get('name') as string
  const email = formData.get('email') as string
  const phone = formData.get('phone') as string
  const message = formData.get('message') as string

  // Validation
  const errors: Record<string, string> = {}

  if (!name || name.trim().length < 2) {
    errors.name = 'Please enter a valid name'
  }

  if (!email || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
    errors.email = 'Please enter a valid email address'
  }

  if (!message || message.trim().length < 10) {
    errors.message = 'Please enter a message (at least 10 characters)'
  }

  if (Object.keys(errors).length > 0) {
    return {
      success: false,
      message: 'Please fix the errors below',
      errors
    }
  }

  // Simulate processing delay
  await new Promise(resolve => setTimeout(resolve, 1000))

  // In production, you would:
  // - Send email notification
  // - Save to database
  // - Integrate with CRM

  console.log('Contact form submitted:', { name, email, phone, message })

  return {
    success: true,
    message: 'Thank you for your message! We will get back to you within 24 hours.'
  }
}
