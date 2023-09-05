<template>
    <div class="authentication">
        <v-container>
            <v-row align="center" justify="center">
                <v-col cols="12" sm="10" class="align-center">
                    <v-card class="elevation-6 mt-12 mx-auto rounded-xl" >
                        <v-row>
                            <v-col cols="12" md="6" style="background: #3F51B5;">
                                <div style="text-align: center; padding: 180px 0;">
                                    <v-card-text class="white--text" style="color:#ffff;">
                                        <h3 class="text-center" style="font-size:x-large;">Welcome !</h3>
                                        <br />
                                        <h4 class="text-center" style="font-size: large;">
                                            巨思科技(股)公司內網
                                        </h4>
                                        <img src="@/assets/images/login.svg" width="400" />
                                    </v-card-text>
                                </div>
                            </v-col>
                            <v-col cols="12" md="6">
                                <div style="text-align: center; padding: 180px 0;">
                                    <v-card-text class="mt-12">
                                        <h2 class="text-center">
                                            Login
                                        </h2>

                                        <LoginForm />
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
    import Logo from '@/components/LoginForm.vue';
    import LoginForm from '@/components/LoginForm.vue';
</script>


