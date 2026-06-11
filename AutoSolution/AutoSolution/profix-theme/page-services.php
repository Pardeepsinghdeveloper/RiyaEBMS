<?php get_header(); ?>

<!-- PAGE HERO -->
<section class="page-hero">
    <div class="container text-center">
        <h1>Our Services</h1>
        <p>Everything your car needs, all under one roof</p>
        <nav aria-label="breadcrumb">
            <ol class="breadcrumb justify-content-center">
                <li class="breadcrumb-item"><a href="<?php echo esc_url( home_url( '/' ) ); ?>">Home</a></li>
                <li class="breadcrumb-item active">Services</li>
            </ol>
        </nav>
    </div>
</section>

<!-- SERVICES GRID -->
<section class="section-pad bg-dark-1">
    <div class="container">
        <div class="row g-4">
            <?php
            $services = [
                [
                    'icon'  => 'bi-tools',
                    'title' => 'Car Repair',
                    'desc'  => 'From minor dents to major mechanical failures, our certified technicians handle it all. We use OEM-quality parts and back every repair with our 12-month warranty.',
                    'items' => [ 'Engine repair & rebuild', 'Transmission service', 'Suspension & steering', 'Exhaust system repair' ],
                ],
                [
                    'icon'  => 'bi-droplet-fill',
                    'title' => 'Oil Change',
                    'desc'  => 'Regular oil changes are the single most important thing you can do for your engine. We offer synthetic, semi-synthetic, and conventional oil options.',
                    'items' => [ 'Synthetic oil change', 'Oil filter replacement', 'Fluid level top-up', 'Multi-point inspection' ],
                ],
                [
                    'icon'  => 'bi-cpu',
                    'title' => 'Engine Diagnostics',
                    'desc'  => 'Our state-of-the-art OBD-II scanners read every fault code in your vehicle\'s computer, giving us an accurate picture of what\'s wrong before we touch a thing.',
                    'items' => [ 'Check engine light scan', 'Live data analysis', 'Emissions testing', 'Performance tuning' ],
                ],
                [
                    'icon'  => 'bi-disc',
                    'title' => 'Brake Service',
                    'desc'  => 'Don\'t compromise on safety. We inspect, repair, and replace brake pads, rotors, calipers, and brake fluid to keep your stopping power at its best.',
                    'items' => [ 'Brake pad replacement', 'Rotor resurfacing/replacement', 'Caliper service', 'Brake fluid flush' ],
                ],
                [
                    'icon'  => 'bi-stars',
                    'title' => 'Car Wash & Detailing',
                    'desc'  => 'Our professional detailing service goes far beyond a standard wash. We restore your car\'s paint, clean every surface, and protect it for months to come.',
                    'items' => [ 'Full exterior wash & wax', 'Interior deep clean', 'Engine bay degreasing', 'Paint correction & polish' ],
                ],
                [
                    'icon'  => 'bi-lightning-charge',
                    'title' => 'Electrical Repair',
                    'desc'  => 'Modern cars are computers on wheels. Our electricians diagnose and repair everything from dead batteries to complex wiring faults and ECU issues.',
                    'items' => [ 'Battery replacement', 'Alternator & starter', 'Wiring & fuse repair', 'ECU diagnostics' ],
                ],
                [
                    'icon'  => 'bi-thermometer-half',
                    'title' => 'AC & Heating',
                    'desc'  => 'Stay comfortable year-round. We service, regas, and repair your vehicle\'s air conditioning and heating systems quickly and affordably.',
                    'items' => [ 'AC regas & recharge', 'Compressor replacement', 'Heater core service', 'Cabin filter replacement' ],
                ],
                [
                    'icon'  => 'bi-circle',
                    'title' => 'Tyre Services',
                    'desc'  => 'From puncture repairs to full tyre replacements and wheel alignments, we keep your rubber in top shape for a safe, smooth ride.',
                    'items' => [ 'Tyre fitting & balancing', 'Wheel alignment', 'Puncture repair', 'Tyre rotation' ],
                ],
                [
                    'icon'  => 'bi-calendar2-check',
                    'title' => 'Scheduled Maintenance',
                    'desc'  => 'Follow your manufacturer\'s service schedule with us. We keep detailed records and remind you when your next service is due.',
                    'items' => [ 'Logbook servicing', 'Timing belt replacement', 'Coolant flush', 'Spark plug replacement' ],
                ],
            ];
            foreach ( $services as $s ) : ?>
            <div class="col-md-6 col-lg-4">
                <div class="service-detail-card">
                    <div class="sdc-icon"><i class="bi <?php echo esc_attr( $s['icon'] ); ?>"></i></div>
                    <h4><?php echo esc_html( $s['title'] ); ?></h4>
                    <p><?php echo esc_html( $s['desc'] ); ?></p>
                    <ul class="sdc-list">
                        <?php foreach ( $s['items'] as $item ) : ?>
                        <li><i class="bi bi-check2"></i><?php echo esc_html( $item ); ?></li>
                        <?php endforeach; ?>
                    </ul>
                    <a href="<?php echo esc_url( home_url( '/booking' ) ); ?>" class="btn btn-outline-accent mt-3">
                        Book This Service
                    </a>
                </div>
            </div>
            <?php endforeach; ?>
        </div>
    </div>
</section>

<!-- PRICING -->
<section class="section-pad bg-dark-2">
    <div class="container">
        <div class="section-header text-center">
            <span class="section-tag">Pricing</span>
            <h2 class="section-title">Service Packages</h2>
            <p class="section-sub">Transparent pricing — no surprises</p>
        </div>
        <div class="row g-4 mt-2">
            <?php
            $plans = [
                [ 'name' => 'Basic Service',    'price' => '49',  'popular' => false, 'items' => [ 'Oil & Filter Change', 'Tyre Pressure Check', 'Fluid Top-Up', 'Visual Inspection', '20-Point Check' ] ],
                [ 'name' => 'Standard Service', 'price' => '129', 'popular' => true,  'items' => [ 'Everything in Basic', 'Brake Inspection', 'Air Filter Replacement', 'Battery Test', 'Engine Diagnostics Scan' ] ],
                [ 'name' => 'Full Service',     'price' => '249', 'popular' => false, 'items' => [ 'Everything in Standard', 'Spark Plug Replacement', 'Transmission Check', 'AC System Check', 'Full Detailing Wash' ] ],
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

<!-- CTA -->
<section class="cta-section">
    <div class="container text-center">
        <h2>Not Sure What You Need?</h2>
        <p>Contact us and we'll recommend the right service for your vehicle.</p>
        <div class="d-flex gap-3 justify-content-center flex-wrap">
            <a href="<?php echo esc_url( home_url( '/booking' ) ); ?>" class="btn btn-accent btn-lg">Book a Service</a>
            <a href="<?php echo esc_url( home_url( '/contact' ) ); ?>" class="btn btn-outline-light btn-lg">Get a Quote</a>
        </div>
    </div>
</section>

<?php get_footer(); ?>
