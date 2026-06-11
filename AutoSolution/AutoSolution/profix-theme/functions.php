<?php
if ( ! defined( 'ABSPATH' ) ) exit;

/* ------------------------------------------------------------------
   Theme Setup
------------------------------------------------------------------ */
function profix_setup() {
    add_theme_support( 'title-tag' );
    add_theme_support( 'post-thumbnails' );
    add_theme_support( 'html5', [ 'search-form', 'comment-form', 'gallery', 'caption' ] );
    add_theme_support( 'custom-logo' );

    register_nav_menus( [
        'primary' => __( 'Primary Menu', 'profix' ),
    ] );
}
add_action( 'after_setup_theme', 'profix_setup' );

/* ------------------------------------------------------------------
   Enqueue Assets
------------------------------------------------------------------ */
function profix_enqueue() {
    wp_enqueue_style( 'bootstrap',
        'https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css', [], '5.3.2' );
    wp_enqueue_style( 'bootstrap-icons',
        'https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css', [], '1.11.3' );
    wp_enqueue_style( 'google-fonts',
        'https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800;900&family=Oswald:wght@500;600;700&display=swap', [], null );
    wp_enqueue_style( 'profix-main',
        get_template_directory_uri() . '/assets/css/main.css', [ 'bootstrap' ], '1.0.0' );

    wp_enqueue_script( 'bootstrap-js',
        'https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js', [], '5.3.2', true );
    wp_enqueue_script( 'profix-main',
        get_template_directory_uri() . '/assets/js/main.js', [ 'bootstrap-js' ], '1.0.0', true );
}
add_action( 'wp_enqueue_scripts', 'profix_enqueue' );

/* ------------------------------------------------------------------
   Booking Form Handler
------------------------------------------------------------------ */
function profix_handle_booking() {
    if ( ! isset( $_POST['profix_booking_nonce'] ) ||
         ! wp_verify_nonce( $_POST['profix_booking_nonce'], 'profix_booking' ) ) {
        wp_die( 'Security check failed.' );
    }

    $name     = sanitize_text_field( $_POST['booking_name'] ?? '' );
    $phone    = sanitize_text_field( $_POST['booking_phone'] ?? '' );
    $email    = sanitize_email( $_POST['booking_email'] ?? '' );
    $car      = sanitize_text_field( $_POST['booking_car'] ?? '' );
    $service  = sanitize_text_field( $_POST['booking_service'] ?? '' );
    $date     = sanitize_text_field( $_POST['booking_date'] ?? '' );
    $time     = sanitize_text_field( $_POST['booking_time'] ?? '' );
    $notes    = sanitize_textarea_field( $_POST['booking_notes'] ?? '' );

    $to      = get_option( 'admin_email' );
    $subject = "New Booking Request – $service";
    $body    = "Name: $name\nPhone: $phone\nEmail: $email\nCar: $car\nService: $service\nDate: $date\nTime: $time\nNotes: $notes";
    wp_mail( $to, $subject, $body );

    wp_redirect( add_query_arg( 'booking', 'success', wp_get_referer() ) );
    exit;
}
add_action( 'admin_post_nopriv_profix_booking', 'profix_handle_booking' );
add_action( 'admin_post_profix_booking',        'profix_handle_booking' );

/* ------------------------------------------------------------------
   Contact Form Handler
------------------------------------------------------------------ */
function profix_handle_contact() {
    if ( ! isset( $_POST['profix_contact_nonce'] ) ||
         ! wp_verify_nonce( $_POST['profix_contact_nonce'], 'profix_contact' ) ) {
        wp_die( 'Security check failed.' );
    }

    $name    = sanitize_text_field( $_POST['contact_name'] ?? '' );
    $email   = sanitize_email( $_POST['contact_email'] ?? '' );
    $phone   = sanitize_text_field( $_POST['contact_phone'] ?? '' );
    $message = sanitize_textarea_field( $_POST['contact_message'] ?? '' );

    $to      = get_option( 'admin_email' );
    $subject = "New Contact Message from $name";
    $body    = "Name: $name\nEmail: $email\nPhone: $phone\nMessage: $message";
    wp_mail( $to, $subject, $body );

    wp_redirect( add_query_arg( 'contact', 'success', wp_get_referer() ) );
    exit;
}
add_action( 'admin_post_nopriv_profix_contact', 'profix_handle_contact' );
add_action( 'admin_post_profix_contact',        'profix_handle_contact' );
