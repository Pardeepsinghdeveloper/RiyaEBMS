import { contactInfo } from '@/lib/models/garage-data'

export function MapEmbed() {
  return (
    <div className="w-full overflow-hidden rounded-xl border">
      <iframe
        src={contactInfo.mapEmbedUrl}
        width="100%"
        height="400"
        style={{ border: 0 }}
        allowFullScreen
        loading="lazy"
        referrerPolicy="no-referrer-when-downgrade"
        title="AutoPro Garage Location"
        className="w-full"
      />
    </div>
  )
}
