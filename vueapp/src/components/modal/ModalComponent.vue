<template>
    <Teleport to="body">
        <div ref="modalElement"
             class="modal fade"
             :id="modalId"
             tabindex="-1"
             :aria-labelledby="`${modalId}Label`"
             aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" :id="`${modalId}Label`">{{ title }}</h5>
                        <button type="button" class="btn-close" @click="close" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <slot name="modal-body"></slot>
                    </div>
                    <div class="modal-footer">
                        <slot name="footer"></slot>
                    </div>
                </div>
            </div>
        </div>
    </Teleport>
</template>

<script lang="ts">
    import { defineComponent } from 'vue';

    export default defineComponent({
        name: 'ModalComponent',
        props: {
            title: {
                type: String,
                required: true
            },
            modalId: {
                type: String,
                default: 'modalWindow'
            }
        },
        emits: ['closed', 'opened'],
        data() {
            return {
                // @ts-ignore
                modalInstance: null as any
            }
        },
        mounted() {
            this.initModal();
        },
        beforeUnmount() {
            this.cleanup();
        },
        methods: {
            initModal() {
                // @ts-ignore
                const bootstrap = (window as any).bootstrap;
                if (!bootstrap || !bootstrap.Modal) return;

                const element = this.$refs.modalElement as HTMLElement;
                if (!element) return;

                // Создаём instance Bootstrap Modal
                this.modalInstance = bootstrap.Modal.getOrCreateInstance(element, {
                    backdrop: true,
                    keyboard: true
                });

                // Слушаем события Bootstrap
                element.addEventListener('shown.bs.modal', () => {
                    this.$emit('opened');
                });

                element.addEventListener('hidden.bs.modal', () => {
                    this.$emit('closed');
                });
            },
            open() {
                if (this.modalInstance) {
                    this.modalInstance.show();
                }
            },
            close() {
                if (this.modalInstance) {
                    this.modalInstance.hide();
                }
            },
            cleanup() {
                const element = this.$refs.modalElement as HTMLElement;

                // 1. Закрываем модалку если открыта
                if (this.modalInstance) {
                    try {
                        this.modalInstance.hide();
                        this.modalInstance.dispose();
                    } catch (e) {
                        console.warn('Error disposing modal:', e);
                    }
                    this.modalInstance = null;
                }

                // 2. Принудительно удаляем backdrop
                if (element) {
                    element.classList.remove('show');
                    element.style.display = 'none';
                }

                const backdrop = document.querySelector('.modal-backdrop');
                if (backdrop) {
                    backdrop.remove();
                }

                // 3. Очищаем body
                document.body.classList.remove('modal-open');
                document.body.style.removeProperty('overflow');
                document.body.style.removeProperty('padding-right');
            }
        }
    });
</script>

<style>
</style>