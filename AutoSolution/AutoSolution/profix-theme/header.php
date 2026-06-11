<!DOCTYPE html>
<html <?php language_attributes(); ?>>
<head>
    <meta charset="<?php bloginfo( 'charset' ); ?>">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <meta name="description" content="ProFix Auto Garage – Reliable car repair, oil change, engine diagnostics, brake service and detailing. Book your service today.">
    <?php wp_head(); ?>
</head>
<body <?php body_class(); ?>>
<?php wp_body_open(); ?>

<!-- ===== NAVBAR ===== -->
<nav class="navbar navbar-expand-lg navbar-dark fixed-top" id="mainNav">
    <div class="container">
        <a class="navbar-brand" href="<?php echo esc_url( home_url( '/' ) ); ?>">
            <i class="bi bi-wrench-adjustable-circle-fill"></i>
            ProFix <span>Auto Garage</span>
        </a>
        <button class="navbar-toggler" type="button"
                data-bs-toggle="collapse" data-bs-target="#navMenu"
                aria-controls="navMenu" aria-expanded="false" aria-label="Toggle navigation">
            <span class="navbar-toggler-icon"></span>
        </button>
        <div class="collapse navbar-collapse" id="navMenu">
            <?php
            wp_nav_menu( [
                'theme_location' => 'primary',
                'container'      => false,
                'menu_class'     => 'navbar-nav ms-auto',
                'fallback_cb'    => 'profix_fallback_menu',
            ] );
            ?>
            <a href="<?php echo esc_url( get_permalink( get_page_by_path( 'booking' ) ) ); ?>"
               class="btn btn-accent ms-lg-3">
                <i class="bi bi-calendar-check me-1"></i> Book Now
            </a>
        </div>
    </div>
</nav>

<?php
function profix_fallback_menu() {
    $pages = [ 'Home' => '/', 'Services' => '/services', 'About' => '/about', 'Booking' => '/booking', 'Contact' => '/contact' ];
    echo '<ul class="navbar-nav ms-auto">';
    foreach ( $pages as $label => $path ) {
        echo '<li class="nav-item"><a class="nav-link" href="' . esc_url( home_url( $path ) ) . '">' . esc_html( $label ) . '</a></li>';
    }
    echo '</ul>';
}
?>
