<template>
    <div class="authentication">
        <v-container>
            <v-row align="center" justify="center">
                <v-col cols="12" sm="10" class="align-center">
                    <v-card class="elevation-6 mt-12 mx-auto">
                        <v-row>
                            <v-col cols="12" md="6" >
                                <v-card-text class="mt-12">
                                    <h2 class="text-center">
                                        系統登入
                                    </h2>

                                    <LoginForm />
                                </v-card-text>
                            </v-col>
                            <v-col cols="12" md="6" class="blue rounded-bl-xl">
                                <div style="text-align: center; padding: 180px 0;">
                                    <v-card-text class="white--text">
                                        <h3 class="text-center ">初次登入</h3>
                                        <h6 class="text-center">
                                            請建立新進人員資料，謝謝!
                                        </h6>
                                        <RouterLink to="/register"
                                                    class="text-primary text-decoration-none text-body-1 opacity-1 font-weight-medium pl-2">
                                            Create an account
                                        </RouterLink>
                                    </v-card-text>
                                </div>
                            </v-col>
                        </v-row>
                    </v-card>
                </v-col>
            </v-row>
        </v-container>
    </div>
</template>


<script setup lang="ts">
    import { ref } from 'vue';
    import LoginForm from '@/components/LoginForm.vue';
</script>


