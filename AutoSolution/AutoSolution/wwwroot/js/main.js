/* ===================================
   Khalsa Motors - Main JavaScript
   =================================== */

// Declare variables before using them
var $ = window.jQuery;
var AOS = window.AOS;
var bootstrap = window.bootstrap;

$(document).ready(function() {
    // Initialize AOS Animations
    AOS.init({
        duration: 800,
        easing: 'ease-out',
        once: true,
        offset: 100
    });

    // Navbar scroll effect
    $(window).scroll(function() {
        if ($(this).scrollTop() > 50) {
            $('.navbar').addClass('scrolled');
        } else {
            $('.navbar').removeClass('scrolled');
        }
    });

    // Smooth scroll for anchor links
    $('a[href^="#"]').on('click', function(e) {
        e.preventDefault();
        var target = $(this.hash);
        if (target.length) {
            $('html, body').animate({
                scrollTop: target.offset().top - 80
            }, 800);
        }
    });

    // Form validation
    (function() {
        'use strict';
        var forms = document.querySelectorAll('.needs-validation');
        Array.prototype.slice.call(forms).forEach(function(form) {
            form.addEventListener('submit', function(event) {
                if (!form.checkValidity()) {
                    event.preventDefault();
                    event.stopPropagation();
                }
                form.classList.add('was-validated');
            }, false);
        });
    })();

    // Contact Form Handler
    $('#contactForm').on('submit', function(e) {
        e.preventDefault();
        
        if (this.checkValidity()) {
            var $btn = $(this).find('button[type="submit"]');
            var originalText = $btn.html();
            
            // Show loading state
            $btn.prop('disabled', true).html('<span class="loading"></span> Sending...');
            
            // Simulate form submission (replace with actual AJAX call)
            setTimeout(function() {
                $btn.prop('disabled', false).html(originalText);
                $('#contactForm')[0].reset();
                $('#contactForm').removeClass('was-validated');
                
                // Show success message
                showAlert('success', 'Thank you! Your message has been sent successfully. We\'ll get back to you soon.');
            }, 2000);
        }
        
        $(this).addClass('was-validated');
    });

    // Booking Form Handler
    $('#bookingForm').on('submit', function(e) {
        e.preventDefault();
        
        if (this.checkValidity()) {
            var $btn = $(this).find('button[type="submit"]');
            var originalText = $btn.html();
            
            // Show loading state
            $btn.prop('disabled', true).html('<span class="loading"></span> Booking...');
            
            // Simulate form submission (replace with actual AJAX call)
            setTimeout(function() {
                $btn.prop('disabled', false).html(originalText);
                $('#bookingForm')[0].reset();
                $('#bookingForm').removeClass('was-validated');
                
                // Show success message
                showAlert('success', 'Your appointment has been booked successfully! We\'ll send you a confirmation email shortly.');
            }, 2000);
        }
        
        $(this).addClass('was-validated');
    });

    // Alert function
    function showAlert(type, message) {
        var alertClass = type === 'success' ? 'alert-success-custom' : 'alert-error-custom';
        var iconClass = type === 'success' ? 'bi-check-circle-fill' : 'bi-exclamation-circle-fill';
        
        var alertHtml = '<div class="' + alertClass + ' alert-dismissible fade show mb-4" role="alert">' +
            '<i class="bi ' + iconClass + ' me-2"></i>' + message +
            '<button type="button" class="btn-close" data-bs-dismiss="alert"></button>' +
            '</div>';
        
        // Insert alert before the form
        $('.form-container').prepend(alertHtml);
        
        // Auto-dismiss after 5 seconds
        setTimeout(function() {
            $('.alert-dismissible').fadeOut(function() {
                $(this).remove();
            });
        }, 5000);
    }

    // Phone number formatting
    $('input[type="tel"]').on('input', function() {
        var value = $(this).val().replace(/\D/g, '');
        if (value.length > 10) {
            value = value.substr(0, 10);
        }
        if (value.length >= 6) {
            value = '(' + value.substr(0, 3) + ') ' + value.substr(3, 3) + '-' + value.substr(6);
        } else if (value.length >= 3) {
            value = '(' + value.substr(0, 3) + ') ' + value.substr(3);
        }
        $(this).val(value);
    });

    // Set minimum date for booking
    var today = new Date();
    var dd = String(today.getDate()).padStart(2, '0');
    var mm = String(today.getMonth() + 1).padStart(2, '0');
    var yyyy = today.getFullYear();
    today = yyyy + '-' + mm + '-' + dd;
    $('#preferredDate').attr('min', today);

    // Counter animation
    function animateCounters() {
        $('.stat-number').each(function() {
            var $this = $(this);
            if (!$this.hasClass('counted')) {
                var countTo = $this.text().replace(/[^0-9]/g, '');
                var suffix = $this.text().replace(/[0-9]/g, '');
                
                $({ countNum: 0 }).animate({
                    countNum: countTo
                }, {
                    duration: 2000,
                    easing: 'swing',
                    step: function() {
                        $this.text(Math.floor(this.countNum) + suffix);
                    },
                    complete: function() {
                        $this.text(countTo + suffix);
                        $this.addClass('counted');
                    }
                });
            }
        });
    }

    // Trigger counter animation when in viewport
    var observer = new IntersectionObserver(function(entries) {
        entries.forEach(function(entry) {
            if (entry.isIntersecting) {
                animateCounters();
            }
        });
    }, { threshold: 0.5 });

    document.querySelectorAll('.stats-grid').forEach(function(el) {
        observer.observe(el);
    });

    // Back to top button
    $(window).scroll(function() {
        if ($(this).scrollTop() > 300) {
            $('#backToTop').fadeIn();
        } else {
            $('#backToTop').fadeOut();
        }
    });

    $('#backToTop').on('click', function(e) {
        e.preventDefault();
        $('html, body').animate({ scrollTop: 0 }, 800);
    });

    // Image lazy loading fallback
    if ('loading' in HTMLImageElement.prototype) {
        document.querySelectorAll('img[loading="lazy"]').forEach(function(img) {
            img.src = img.dataset.src;
        });
    }

    // Active nav link highlight
    var currentPage = window.location.pathname.split('/').pop() || 'index.html';
    $('.nav-link').each(function() {
        var href = $(this).attr('href');
        if (href === currentPage) {
            $(this).addClass('active');
        } else {
            $(this).removeClass('active');
        }
    });

    // Testimonial carousel auto-play with pause on hover
    var testimonialCarousel = document.getElementById('testimonialCarousel');
    if (testimonialCarousel) {
        var carousel = new bootstrap.Carousel(testimonialCarousel, {
            interval: 5000,
            wrap: true
        });

        $(testimonialCarousel).hover(
            function() { carousel.pause(); },
            function() { carousel.cycle(); }
        );
    }
});
