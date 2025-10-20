<template>
    <div class="about-page">
        <!-- head Section -->
        <section class="about-head">
            <div class="container">
                <div class="head-content text-center">
                    <h1 class="head-title">{{ $t('about.title') }}</h1>
                </div>
            </div>
        </section>

        <!-- Main Content -->
        <section class="about-content">
            <div class="container">
                <div class="about-card">
                    <!-- Profile Header -->
                    <div class="profile-header">
                        <!--TODO: подобрать хорошее фото-->
                        <!--<div class="profile-avatar">-->
                            <!--<img src="@/assets/images/profile-avatar.jpg" alt="Profile Avatar" />-->
                        <!--</div>-->
                        <div class="profile-info">
                            <h2 class="profile-name">{{ $t('about.name') }}</h2>
                            <p class="profile-bio">{{ $t('about.description') }}</p>
                        </div>
                    </div>

                    <!-- Professional Info -->
                    <div class="info-section">
                        <div class="section-header">
                            <i class="bi bi-briefcase"></i>
                            <h3>{{ $t('about.professional.title') }}</h3>
                        </div>
                        <ul class="feature-list">
                            <li class="feature-item">
                                <i class="bi bi-code-slash"></i>
                                <div>
                                    <strong>{{ $t('about.professional.experience') }}</strong>
                                    <p>Более 5 лет коммерческой разработки</p>
                                </div>
                            </li>
                            <li class="feature-item">
                                <i class="bi bi-tools"></i>
                                <div>
                                    <strong>{{ $t('about.professional.skills') }}</strong>
                                    <p>Vue.js, TypeScript, .NET, SQL, Docker</p>
                                </div>
                            </li>
                            <li class="feature-item">
                                <i class="bi bi-rocket-takeoff"></i>
                                <div>
                                    <strong>{{ $t('about.professional.currentProjects') }}</strong>
                                    <p>Разработка веб-приложений и микросервисов</p>
                                </div>
                            </li>
                        </ul>
                    </div>

                    <!-- Hobbies -->
                    <div class="info-section">
                        <div class="section-header">
                            <i class="bi bi-heart"></i>
                            <h3>{{ $t('about.hobbies.title') }}</h3>
                        </div>
                        <div class="hobbies-grid">
                            <div class="hobby-item">
                                <i class="bi bi-music-note-beamed"></i>
                                <span>Музыка</span>
                            </div>
                            <div class="hobby-item">
                                <i class="bi bi-controller"></i>
                                <span>Гейминг</span>
                            </div>
                            <div class="hobby-item">
                                <i class="bi bi-book"></i>
                                <span>Чтение</span>
                            </div>
                            <div class="hobby-item">
                                <i class="bi bi-code-square"></i>
                                <span>Программирование</span>
                            </div>
                        </div>
                        <p class="hobbies-description">{{ $t('about.hobbies.description') }}</p>
                    </div>

                    <!-- Contact -->
                    <div class="info-section">
                        <div class="section-header">
                            <i class="bi bi-envelope"></i>
                            <h3>{{ $t('about.contact.title') }}</h3>
                        </div>
                        <div class="contact-actions">
                            <a href="https://t.me/aparshukov"
                               class="telegram-btn"
                               target="_blank"
                               rel="noopener noreferrer">
                                <div class="btn-content">
                                    <i class="bi bi-telegram"></i>
                                    <div class="btn-text">
                                        <span class="btn-title">{{ $t('about.contact.telegram') }}</span>
                                        <span class="btn-subtitle">Написать сообщение</span>
                                    </div>
                                </div>
                                <i class="bi bi-arrow-up-right"></i>
                            </a>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
</template>

<script lang="ts">
    import { defineComponent } from 'vue';

    export default defineComponent({
        name: 'AboutPage',
    });
</script>

<style scoped>
    .about-page {
        min-height: 100vh;
        background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 50%, #ffffff 100%);
    }

    .about-head {
        background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
        color: white;
        padding: 4rem 0 3rem;
        text-align: center;
        position: relative;
        overflow: hidden;
    }

        .about-head::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background: url('@/assets/images/pattern.svg') center/cover;
            opacity: 0.1;
        }

    .head-content {
        position: relative;
        z-index: 2;
    }

    .head-title {
        font-size: 3rem;
        font-weight: 800;
        margin-bottom: 1rem;
        background: linear-gradient(135deg, #ffffff 0%, #f8f9fa 100%);
        -webkit-background-clip: text;
        -webkit-text-fill-color: transparent;
        background-clip: text;
    }

    .head-subtitle {
        font-size: 1.25rem;
        opacity: 0.9;
        font-weight: 300;
    }

    .about-content {
        padding: 3rem 0;
    }

    .about-card {
        background: rgba(255, 255, 255, 0.9);
        backdrop-filter: blur(10px);
        border-radius: 24px;
        border: 1px solid rgba(255, 255, 255, 0.3);
        box-shadow: 0 10px 40px rgba(0, 0, 0, 0.1), inset 0 1px 0 rgba(255, 255, 255, 0.6);
        overflow: hidden;
        max-width: 800px;
        margin: 0 auto;
    }

    .profile-header {
        display: flex;
        align-items: center;
        gap: 2rem;
        padding: 3rem 2rem 2rem;
        background: linear-gradient(135deg, rgba(102, 126, 234, 0.05) 0%, rgba(118, 75, 162, 0.05) 100%);
        border-bottom: 1px solid rgba(0, 0, 0, 0.1);
    }

    .profile-avatar {
        width: 120px;
        height: 120px;
        border-radius: 50%;
        overflow: hidden;
        border: 4px solid rgba(255, 255, 255, 0.8);
        box-shadow: 0 8px 25px rgba(0, 0, 0, 0.15);
    }

        .profile-avatar img {
            width: 100%;
            height: 100%;
            object-fit: cover;
        }

    .profile-info {
        flex: 1;
    }

    .profile-name {
        font-size: 2rem;
        font-weight: 700;
        color: #2c3e50;
        margin-bottom: 0.5rem;
    }

    .profile-bio {
        font-size: 1.1rem;
        color: #6c757d;
        line-height: 1.6;
        margin: 0;
    }

    .info-section {
        padding: 2rem;
        border-bottom: 1px solid rgba(0, 0, 0, 0.1);
    }

        .info-section:last-child {
            border-bottom: none;
        }

    .section-header {
        display: flex;
        align-items: center;
        gap: 1rem;
        margin-bottom: 1.5rem;
    }

        .section-header i {
            font-size: 1.5rem;
            color: #667eea;
        }

        .section-header h3 {
            font-size: 1.5rem;
            font-weight: 600;
            color: #2c3e50;
            margin: 0;
        }

    .feature-list {
        list-style: none;
        padding: 0;
        margin: 0;
    }

    .feature-item {
        display: flex;
        align-items: flex-start;
        gap: 1rem;
        padding: 1rem;
        background: rgba(102, 126, 234, 0.05);
        border-radius: 12px;
        margin-bottom: 1rem;
        transition: all 0.3s ease;
        border: 1px solid transparent;
    }

        .feature-item:hover {
            background: rgba(102, 126, 234, 0.1);
            border-color: rgba(102, 126, 234, 0.2);
            transform: translateY(-2px);
        }

        .feature-item:last-child {
            margin-bottom: 0;
        }

        .feature-item i {
            font-size: 1.25rem;
            color: #667eea;
            margin-top: 0.25rem;
            flex-shrink: 0;
        }

        .feature-item strong {
            display: block;
            color: #2c3e50;
            font-weight: 600;
            margin-bottom: 0.25rem;
        }

        .feature-item p {
            color: #6c757d;
            margin: 0;
            font-size: 0.95rem;
        }

    .hobbies-grid {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(140px, 1fr));
        gap: 1rem;
        margin-bottom: 1.5rem;
    }

    .hobby-item {
        display: flex;
        flex-direction: column;
        align-items: center;
        gap: 0.5rem;
        padding: 1rem;
        background: rgba(102, 126, 234, 0.05);
        border-radius: 12px;
        transition: all 0.3s ease;
        border: 1px solid transparent;
    }

        .hobby-item:hover {
            background: rgba(102, 126, 234, 0.1);
            border-color: rgba(102, 126, 234, 0.2);
            transform: translateY(-2px);
        }

        .hobby-item i {
            font-size: 1.5rem;
            color: #667eea;
        }

        .hobby-item span {
            font-weight: 500;
            color: #2c3e50;
            font-size: 0.9rem;
        }

    .hobbies-description {
        color: #6c757d;
        line-height: 1.6;
        margin: 0;
        font-size: 1rem;
    }

    .contact-actions {
        display: flex;
        justify-content: center;
    }

    .telegram-btn {
        display: flex;
        align-items: center;
        justify-content: space-between;
        width: 100%;
        max-width: 300px;
        padding: 1.25rem 1.5rem;
        background: linear-gradient(135deg, #0088cc 0%, #0077b5 100%);
        color: white;
        text-decoration: none;
        border-radius: 16px;
        transition: all 0.3s ease;
        box-shadow: 0 4px 15px rgba(0, 136, 204, 0.3);
        border: 1px solid rgba(255, 255, 255, 0.2);
    }

        .telegram-btn:hover {
            transform: translateY(-3px);
            box-shadow: 0 8px 25px rgba(0, 136, 204, 0.4);
            color: white;
        }

    .btn-content {
        display: flex;
        align-items: center;
        gap: 1rem;
    }

    .telegram-btn .bi-telegram {
        font-size: 2rem;
        color: white;
    }

    .btn-text {
        display: flex;
        flex-direction: column;
        align-items: flex-start;
    }

    .btn-title {
        font-weight: 600;
        font-size: 1.1rem;
    }

    .btn-subtitle {
        font-size: 0.875rem;
        opacity: 0.9;
    }

    .telegram-btn .bi-arrow-up-right {
        font-size: 1.25rem;
        opacity: 0.8;
    }

    /* Анимации */
    @keyframes fadeInUp {
        from {
            opacity: 0;
            transform: translateY(30px);
        }

        to {
            opacity: 1;
            transform: translateY(0);
        }
    }

    .about-card {
        animation: fadeInUp 0.6s ease-out;
    }

    /* Адаптивность */
    @media (max-width: 768px) {
        .about-head {
            padding: 3rem 0 2rem;
        }

        .head-title {
            font-size: 2.5rem;
        }

        .head-subtitle {
            font-size: 1.1rem;
        }

        .about-content {
            padding: 2rem 0;
        }

        .profile-header {
            flex-direction: column;
            text-align: center;
            gap: 1.5rem;
            padding: 2rem 1.5rem 1.5rem;
        }

        .profile-avatar {
            width: 100px;
            height: 100px;
        }

        .profile-name {
            font-size: 1.75rem;
        }

        .info-section {
            padding: 1.5rem;
        }

        .hobbies-grid {
            grid-template-columns: repeat(2, 1fr);
        }

        .section-header {
            flex-direction: column;
            text-align: center;
            gap: 0.5rem;
        }
    }

    @media (max-width: 480px) {
        .head-title {
            font-size: 2rem;
        }

        .about-card {
            margin: 0 0.5rem;
            border-radius: 16px;
        }

        .profile-header,
        .info-section {
            padding: 1.25rem;
        }

        .hobbies-grid {
            grid-template-columns: 1fr;
        }

        .feature-item {
            flex-direction: column;
            text-align: center;
            gap: 0.5rem;
        }

        .telegram-btn {
            padding: 1rem 1.25rem;
        }

        .btn-content {
            flex-direction: column;
            gap: 0.5rem;
            text-align: center;
        }

        .btn-text {
            align-items: center;
        }
    }

    /* Улучшенная доступность */
    @media (prefers-reduced-motion: reduce) {
        .about-card,
        .feature-item,
        .hobby-item,
        .telegram-btn {
            animation: none;
            transition: none;
        }
    }

    /* Фокус-стили */
    .telegram-btn:focus {
        outline: 2px solid #0088cc;
        outline-offset: 2px;
    }
</style>