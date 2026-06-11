<!-- ===== FOOTER ===== -->
<footer class="site-footer">
    <div class="container">
        <div class="row g-5 pb-5">

            <!-- Brand -->
            <div class="col-lg-4">
                <div class="footer-brand">
                    <i class="bi bi-wrench-adjustable-circle-fill"></i>
                    ProFix <span>Auto Garage</span>
                </div>
                <p class="footer-desc">Your trusted partner for all car repair and maintenance needs. Quality service, honest pricing.</p>
                <div class="social-links">
                    <a href="#" aria-label="Facebook"><i class="bi bi-facebook"></i></a>
                    <a href="#" aria-label="Instagram"><i class="bi bi-instagram"></i></a>
                    <a href="#" aria-label="Twitter"><i class="bi bi-twitter-x"></i></a>
                    <a href="#" aria-label="YouTube"><i class="bi bi-youtube"></i></a>
                </div>
            </div>

            <!-- Quick Links -->
            <div class="col-6 col-lg-2">
                <h6 class="footer-heading">Quick Links</h6>
                <ul class="footer-links">
                    <li><a href="<?php echo esc_url( home_url( '/' ) ); ?>">Home</a></li>
                    <li><a href="<?php echo esc_url( home_url( '/services' ) ); ?>">Services</a></li>
                    <li><a href="<?php echo esc_url( home_url( '/about' ) ); ?>">About Us</a></li>
                    <li><a href="<?php echo esc_url( home_url( '/booking' ) ); ?>">Book Service</a></li>
                    <li><a href="<?php echo esc_url( home_url( '/contact' ) ); ?>">Contact</a></li>
                </ul>
            </div>

            <!-- Services -->
            <div class="col-6 col-lg-2">
                <h6 class="footer-heading">Services</h6>
                <ul class="footer-links">
                    <li>Car Repair</li>
                    <li>Oil Change</li>
                    <li>Engine Diagnostics</li>
                    <li>Brake Service</li>
                    <li>Car Detailing</li>
                </ul>
            </div>

            <!-- Contact -->
            <div class="col-lg-4">
                <h6 class="footer-heading">Contact Info</h6>
                <ul class="footer-contact">
                    <li><i class="bi bi-geo-alt-fill"></i> 123 Garage Street, Auto City, AC 4000</li>
                    <li><i class="bi bi-telephone-fill"></i> <a href="tel:+10000000000">+1 (000) 000-0000</a></li>
                    <li><i class="bi bi-envelope-fill"></i> <a href="mailto:info@profixauto.com">info@profixauto.com</a></li>
                    <li><i class="bi bi-clock-fill"></i> Mon – Sat: 8:00 AM – 6:00 PM</li>
                </ul>
            </div>

        </div>

        <div class="footer-bottom">
            <span>&copy; <?php echo date( 'Y' ); ?> ProFix Auto Garage. All rights reserved.</span>
            <span>
                <a href="#">Privacy Policy</a>
                <span class="mx-2">|</span>
                <a href="#">Terms of Service</a>
            </span>
        </div>
    </div>
</footer>

<!-- WhatsApp Float -->
<a href="https://wa.me/10000000000" class="whatsapp-float" target="_blank" rel="noopener" aria-label="Chat on WhatsApp">
    <i class="bi bi-whatsapp"></i>
</a>

<!-- Scroll to Top -->
<button id="scrollTop" aria-label="Scroll to top">
    <i class="bi bi-arrow-up"></i>
</button>

<?php wp_footer(); ?>
</body>
</html>
