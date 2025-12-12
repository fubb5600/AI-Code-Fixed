<template>
    <div class="authentication">
        <v-container fluid class="pa-3">
            <v-row class="h-100vh d-flex justify-center align-center">
                <v-col cols="12" lg="8" class="d-flex align-center">
                    <v-card rounded="md" elevation="10" class="px-sm-1 px-0 withbg mx-auto">

                        <v-row>
                            <v-col class="align-items justify-content-center" cols="12" md="6">
                                <v-card-text class="text-center">
                                    <h4 class="text-h4 font-weight-bold mt-7 text-primary">
                                        巨思科技(股)公司
                                    </h4>
                                    <br />
                                    <h4 class="text-h4 font-weight-bold text-primary">
                                        管理系統
                                    </h4>
                                    <img src="/src/assets/images/logos/MYGIS.png" width="400"   class="mt-5"  v-show="true"/>
                                </v-card-text>
                            </v-col>
                            <v-col class="bg-primary text-white" cols="12" md="6">
                                <v-card-text>
                                    <LoginForm />
                                </v-card-text>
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
    import LoginForm from '@/components/auth/LoginForm.vue';
</script>


