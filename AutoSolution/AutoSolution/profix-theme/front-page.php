<?php get_header(); ?>

<!-- ===== HERO ===== -->
<section class="hero-section">
    <div class="hero-overlay"></div>
    <div class="container hero-content">
        <div class="hero-badge"><i class="bi bi-patch-check-fill me-2"></i>Certified Auto Mechanics</div>
        <h1 class="hero-title">Reliable Car Service<br><span>You Can Trust</span></h1>
        <p class="hero-subtitle">Expert repairs, honest pricing, and fast turnaround — keeping you on the road with confidence.</p>
        <div class="hero-btns">
            <a href="<?php echo esc_url( home_url( '/booking' ) ); ?>" class="btn btn-accent btn-lg">
                <i class="bi bi-calendar-check me-2"></i>Book Service
            </a>
            <a href="<?php echo esc_url( home_url( '/contact' ) ); ?>" class="btn btn-outline-light btn-lg">
                <i class="bi bi-chat-dots me-2"></i>Get Quote
            </a>
        </div>
        <div class="hero-trust">
            <div class="trust-item"><i class="bi bi-shield-check"></i><span>Certified Mechanics</span></div>
            <div class="trust-item"><i class="bi bi-award"></i><span>15+ Years Experience</span></div>
            <div class="trust-item"><i class="bi bi-star-fill"></i><span>5-Star Rated</span></div>
            <div class="trust-item"><i class="bi bi-tools"></i><span>All Makes & Models</span></div>
        </div>
    </div>
    <div class="hero-scroll"><i class="bi bi-chevron-double-down"></i></div>
</section>

<!-- ===== STATS BAR ===== -->
<section class="stats-bar">
    <div class="container">
        <div class="row g-0">
            <div class="col-6 col-md-3 stat-item">
                <span class="stat-num" data-target="15">0</span><span class="stat-suffix">+</span>
                <span class="stat-label">Years Experience</span>
            </div>
            <div class="col-6 col-md-3 stat-item">
                <span class="stat-num" data-target="8500">0</span><span class="stat-suffix">+</span>
                <span class="stat-label">Cars Serviced</span>
            </div>
            <div class="col-6 col-md-3 stat-item">
                <span class="stat-num" data-target="20">0</span><span class="stat-suffix">+</span>
                <span class="stat-label">Expert Mechanics</span>
            </div>
            <div class="col-6 col-md-3 stat-item">
                <span class="stat-num" data-target="98">0</span><span class="stat-suffix">%</span>
                <span class="stat-label">Satisfaction Rate</span>
            </div>
        </div>
    </div>
</section>

<!-- ===== SERVICES OVERVIEW ===== -->
<section class="section-pad bg-dark-2">
    <div class="container">
        <div class="section-header text-center">
            <span class="section-tag">What We Do</span>
            <h2 class="section-title">Our Core Services</h2>
            <p class="section-sub">Comprehensive automotive solutions under one roof</p>
        </div>
        <div class="row g-4 mt-2">
            <?php
            $services = [
                [ 'icon' => 'bi-tools',        'title' => 'Car Repair',          'desc' => 'Full mechanical repairs for all makes and models, from minor fixes to major overhauls.' ],
                [ 'icon' => 'bi-droplet-fill', 'title' => 'Oil Change',          'desc' => 'Quick, clean oil and filter changes using premium synthetic or conventional oil.' ],
                [ 'icon' => 'bi-cpu',          'title' => 'Engine Diagnostics',  'desc' => 'Advanced OBD scanning to pinpoint issues fast and accurately.' ],
                [ 'icon' => 'bi-disc',         'title' => 'Brake Service',       'desc' => 'Pad replacements, rotor resurfacing, and full brake system inspections.' ],
                [ 'icon' => 'bi-stars',        'title' => 'Car Wash & Detailing','desc' => 'Interior and exterior detailing that leaves your car looking showroom fresh.' ],
                [ 'icon' => 'bi-lightning-charge', 'title' => 'Electrical Repair', 'desc' => 'Battery, alternator, wiring, and full electrical system diagnostics and repair.' ],
            ];
            foreach ( $services as $s ) : ?>
            <div class="col-md-6 col-lg-4">
                <div class="service-card">
                    <div class="service-icon"><i class="bi <?php echo esc_attr( $s['icon'] ); ?>"></i></div>
                    <h5><?php echo esc_html( $s['title'] ); ?></h5>
                    <p><?php echo esc_html( $s['desc'] ); ?></p>
                    <a href="<?php echo esc_url( home_url( '/services' ) ); ?>" class="service-link">
                        Learn More <i class="bi bi-arrow-right"></i>
                    </a>
                </div>
            </div>
            <?php endforeach; ?>
        </div>
        <div class="text-center mt-5">
            <a href="<?php echo esc_url( home_url( '/services' ) ); ?>" class="btn btn-accent btn-lg">
                View All Services <i class="bi bi-arrow-right ms-2"></i>
            </a>
        </div>
    </div>
</section>

<!-- ===== WHY CHOOSE US ===== -->
<section class="section-pad bg-dark-1">
    <div class="container">
        <div class="row align-items-center g-5">
            <div class="col-lg-6">
                <div class="why-img-wrap">
                    <img src="<?php echo get_template_directory_uri(); ?>/assets/images/garage-placeholder.jpg"
                         alt="ProFix Auto Garage workshop"
                         onerror="this.style.display='none'; this.nextElementSibling.style.display='flex';">
                    <div class="img-placeholder" style="display:none;">
                        <i class="bi bi-car-front-fill"></i>
                    </div>
                    <div class="why-badge">
                        <i class="bi bi-award-fill"></i>
                        <span>Certified<br>Workshop</span>
                    </div>
                </div>
            </div>
            <div class="col-lg-6">
                <span class="section-tag">Why ProFix</span>
                <h2 class="section-title">The Garage That Puts You First</h2>
                <p class="text-muted-light mb-4">We combine modern diagnostic technology with old-school craftsmanship. No upselling, no surprises — just honest work done right.</p>
                <div class="why-list">
                    <?php
                    $reasons = [
                        [ 'icon' => 'bi-shield-check',   'title' => 'Certified Technicians',   'desc' => 'All mechanics are ASE-certified with ongoing training.' ],
                        [ 'icon' => 'bi-currency-dollar','title' => 'Transparent Pricing',      'desc' => 'Upfront quotes with no hidden fees — ever.' ],
                        [ 'icon' => 'bi-clock-history',  'title' => 'Fast Turnaround',          'desc' => 'Most services completed same day or within 24 hours.' ],
                        [ 'icon' => 'bi-patch-check',    'title' => 'Warranty on All Work',     'desc' => '12-month / 12,000-mile warranty on parts and labor.' ],
                    ];
                    foreach ( $reasons as $r ) : ?>
                    <div class="why-item">
                        <div class="why-icon"><i class="bi <?php echo esc_attr( $r['icon'] ); ?>"></i></div>
                        <div>
                            <h6><?php echo esc_html( $r['title'] ); ?></h6>
                            <p><?php echo esc_html( $r['desc'] ); ?></p>
                        </div>
                    </div>
                    <?php endforeach; ?>
                </div>
            </div>
        </div>
    </div>
</section>

<!-- ===== PRICING ===== -->
<section class="section-pad bg-dark-2">
    <div class="container">
        <div class="section-header text-center">
            <span class="section-tag">Transparent Pricing</span>
            <h2 class="section-title">Service Estimates</h2>
            <p class="section-sub">Basic price guide — final quotes provided after inspection</p>
        </div>
        <div class="row g-4 mt-2">
            <?php
            $plans = [
                [ 'name' => 'Basic Service', 'price' => '49', 'popular' => false, 'items' => [ 'Oil & Filter Change', 'Tyre Pressure Check', 'Fluid Top-Up', 'Visual Inspection', '20-Point Check' ] ],
                [ 'name' => 'Standard Service', 'price' => '129', 'popular' => true, 'items' => [ 'Everything in Basic', 'Brake Inspection', 'Air Filter Replacement', 'Battery Test', 'Engine Diagnostics Scan' ] ],
                [ 'name' => 'Full Service', 'price' => '249', 'popular' => false, 'items' => [ 'Everything in Standard', 'Spark Plug Replacement', 'Transmission Check', 'AC System Check', 'Full Detailing Wash' ] ],
            ];
            foreach ( $plans as $p ) : ?>
            <div class="col-md-4">
                <div class="price-card <?php echo $p['popular'] ? 'popular' : ''; ?>">
                    <?php if ( $p['popular'] ) : ?><div class="popular-badge">Most Popular</div><?php endif; ?>
                    <h5 class="price-name"><?php echo esc_html( $p['name'] ); ?></h5>
                    <div class="price-amount">
                        <span class="price-from">from</span>
                        <span class="price-num">$<?php echo esc_html( $p['price'] ); ?></span>
                    </div>
                    <ul class="price-list">
                        <?php foreach ( $p['items'] as $item ) : ?>
                        <li><i class="bi bi-check-circle-fill"></i><?php echo esc_html( $item ); ?></li>
                        <?php endforeach; ?>
                    </ul>
                    <a href="<?php echo esc_url( home_url( '/booking' ) ); ?>" class="btn <?php echo $p['popular'] ? 'btn-accent' : 'btn-outline-accent'; ?> w-100">
                        Book This Service
                    </a>
                </div>
            </div>
            <?php endforeach; ?>
        </div>
    </div>
</section>

<!-- ===== BEFORE / AFTER ===== -->
<section class="section-pad bg-dark-1">
    <div class="container">
        <div class="section-header text-center">
            <span class="section-tag">Our Work</span>
            <h2 class="section-title">Before &amp; After</h2>
            <p class="section-sub">See the ProFix difference</p>
        </div>
        <div class="row g-4 mt-2">
            <?php
            $ba = [
                [ 'label' => 'Engine Bay Detail', 'before' => 'Grimy, oil-covered engine', 'after' => 'Clean, degreased, like new' ],
                [ 'label' => 'Brake Replacement', 'before' => 'Worn rotors & thin pads',   'after' => 'New rotors, fresh pads installed' ],
                [ 'label' => 'Full Car Detail',   'before' => 'Faded, dirty exterior',      'after' => 'Polished, waxed, showroom shine' ],
            ];
            foreach ( $ba as $item ) : ?>
            <div class="col-md-4">
                <div class="ba-card">
                    <h6 class="ba-label"><?php echo esc_html( $item['label'] ); ?></h6>
                    <div class="ba-row">
                        <div class="ba-side before">
                            <span class="ba-tag">Before</span>
                            <div class="ba-img-placeholder"><i class="bi bi-image"></i></div>
                            <p><?php echo esc_html( $item['before'] ); ?></p>
                        </div>
                        <div class="ba-divider"><i class="bi bi-arrow-right-circle-fill"></i></div>
                        <div class="ba-side after">
                            <span class="ba-tag">After</span>
                            <div class="ba-img-placeholder"><i class="bi bi-image-fill"></i></div>
                            <p><?php echo esc_html( $item['after'] ); ?></p>
                        </div>
                    </div>
                </div>
            </div>
            <?php endforeach; ?>
        </div>
    </div>
</section>

<!-- ===== TESTIMONIALS ===== -->
<section class="section-pad bg-dark-2">
    <div class="container">
        <div class="section-header text-center">
            <span class="section-tag">Customer Reviews</span>
            <h2 class="section-title">What Our Customers Say</h2>
        </div>
        <div class="row g-4 mt-2">
            <?php
            $reviews = [
                [ 'name' => 'James R.',    'car' => 'Toyota Camry',   'stars' => 5, 'text' => 'ProFix diagnosed my engine issue in under an hour. Fair price, fast work. Won\'t go anywhere else.' ],
                [ 'name' => 'Sarah M.',    'car' => 'Honda Civic',    'stars' => 5, 'text' => 'Brought my car in for brakes and an oil change. They were done by noon and the price was exactly as quoted.' ],
                [ 'name' => 'David K.',    'car' => 'Ford F-150',     'stars' => 5, 'text' => 'These guys are the real deal. Honest, professional, and they actually explain what\'s wrong with your car.' ],
                [ 'name' => 'Lisa T.',     'car' => 'BMW 3 Series',   'stars' => 5, 'text' => 'The detailing service is incredible. My car looks better than when I bought it. Highly recommend!' ],
                [ 'name' => 'Mike P.',     'car' => 'Chevrolet Malibu','stars' => 5, 'text' => 'Booked online, dropped off, picked up same day. Smooth process and great communication throughout.' ],
                [ 'name' => 'Anna W.',     'car' => 'Subaru Outback', 'stars' => 5, 'text' => 'Transparent pricing and no upselling. Exactly what you want from a mechanic. My go-to garage now.' ],
            ];
            foreach ( $reviews as $r ) : ?>
            <div class="col-md-6 col-lg-4">
                <div class="review-card">
                    <div class="review-stars">
                        <?php for ( $i = 0; $i < $r['stars']; $i++ ) : ?>
                        <i class="bi bi-star-fill"></i>
                        <?php endfor; ?>
                    </div>
                    <p class="review-text">"<?php echo esc_html( $r['text'] ); ?>"</p>
                    <div class="review-author">
                        <div class="review-avatar"><?php echo esc_html( substr( $r['name'], 0, 1 ) ); ?></div>
                        <div>
                            <strong><?php echo esc_html( $r['name'] ); ?></strong>
                            <small><?php echo esc_html( $r['car'] ); ?></small>
                        </div>
                    </div>
                </div>
            </div>
            <?php endforeach; ?>
        </div>
    </div>
</section>

<!-- ===== FAQ ===== -->
<section class="section-pad bg-dark-1">
    <div class="container">
        <div class="section-header text-center">
            <span class="section-tag">FAQ</span>
            <h2 class="section-title">Frequently Asked Questions</h2>
        </div>
        <div class="row justify-content-center mt-4">
            <div class="col-lg-8">
                <div class="accordion profix-accordion" id="faqAccordion">
                    <?php
                    $faqs = [
                        [ 'q' => 'How do I book a service?',                    'a' => 'Use our online booking form on the Booking page, call us directly, or send a WhatsApp message. We\'ll confirm your appointment within 1 hour.' ],
                        [ 'q' => 'Do you offer a warranty on repairs?',         'a' => 'Yes — all parts and labor come with a 12-month / 12,000-mile warranty. If something isn\'t right, we\'ll fix it at no extra cost.' ],
                        [ 'q' => 'How long does a standard service take?',      'a' => 'A basic oil change takes about 30–45 minutes. A full service typically takes 2–4 hours. We\'ll give you an accurate time estimate when you book.' ],
                        [ 'q' => 'Do you work on all car makes and models?',    'a' => 'Yes, we service all makes and models including domestic, European, and Asian vehicles. Our technicians are trained across all major brands.' ],
                        [ 'q' => 'Can I wait at the garage while my car is serviced?', 'a' => 'Absolutely. We have a comfortable waiting area with Wi-Fi and coffee. For longer jobs, we can also arrange a courtesy drop-off.' ],
                        [ 'q' => 'What payment methods do you accept?',         'a' => 'We accept cash, all major credit/debit cards, and bank transfer. Payment is due on collection of your vehicle.' ],
                    ];
                    foreach ( $faqs as $i => $faq ) :
                        $id = 'faq' . $i;
                    ?>
                    <div class="accordion-item">
                        <h3 class="accordion-header">
                            <button class="accordion-button <?php echo $i > 0 ? 'collapsed' : ''; ?>"
                                    type="button" data-bs-toggle="collapse"
                                    data-bs-target="#<?php echo $id; ?>"
                                    aria-expanded="<?php echo $i === 0 ? 'true' : 'false'; ?>">
                                <?php echo esc_html( $faq['q'] ); ?>
                            </button>
                        </h3>
                        <div id="<?php echo $id; ?>" class="accordion-collapse collapse <?php echo $i === 0 ? 'show' : ''; ?>"
                             data-bs-parent="#faqAccordion">
                            <div class="accordion-body"><?php echo esc_html( $faq['a'] ); ?></div>
                        </div>
                    </div>
                    <?php endforeach; ?>
                </div>
            </div>
        </div>
    </div>
</section>

<!-- ===== CTA BANNER ===== -->
<section class="cta-section">
    <div class="container text-center">
        <h2>Ready to Book Your Service?</h2>
        <p>Join thousands of satisfied customers. Book online in under 2 minutes.</p>
        <div class="d-flex gap-3 justify-content-center flex-wrap">
            <a href="<?php echo esc_url( home_url( '/booking' ) ); ?>" class="btn btn-accent btn-lg">
                <i class="bi bi-calendar-check me-2"></i>Book Now
            </a>
            <a href="tel:+10000000000" class="btn btn-outline-light btn-lg">
                <i class="bi bi-telephone me-2"></i>Call Us
            </a>
        </div>
    </div>
</section>

<?php get_footer(); ?>
