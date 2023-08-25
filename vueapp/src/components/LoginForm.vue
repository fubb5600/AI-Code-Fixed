<template>
    <v-form ref="loginFormRef" @submit.prevent="login">
        <v-row align="center" justify="center">
            <v-col cols="12" sm="10">
                <v-text-field v-model="loginForm.Username"
                              :readonly="loading"
                              :rules="rules.required"
                              label="帳號"
                              outlined
                              dense
                              class="mt-10" clearable />
            </v-col>
            <v-col cols="12" sm="10">
                <v-text-field v-model="loginForm.Password"
                              :readonly="loading"
                              :rules="rules.required"
                              label="密碼"
                              outlined
                              dense clearable />
            </v-col>
            <v-col cols="12" sm="10" class="pt-0">
                <v-btn :loading="loading" type="submit" color="primary" size="large" block flat>登入</v-btn>
            </v-col>
            <v-col cols="12" sm="10" class="align-center">
                <v-alert v-if="errorMessage" type="error" class="text-center">{{ errorMessage }}</v-alert>
            </v-col>
            <br />
        </v-row>
        <br />        
    </v-form>
</template>


<script setup lang="ts">
    import { ref, defineProps, defineEmits } from 'vue';
    import { useRouter } from 'vue-router';
    import { post, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';

    const router = useRouter();
   
    interface LoginViewModel {
        Username: string,
        Password: string
    }; //需跟後臺viewmodel同名

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean]
    }>();

    const loginFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const loading = ref(false);
    const loginForm = ref({
        Username: '',
        Password: '',
    } as LoginViewModel);
    const errorMessage = ref('');
    const rules = ref(RULES);

    const login = async () => {
        const valid = await loginFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;
        errorMessage.value = '';

        const url = '/api/Login';
        const data = loginForm.value;
        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 200) {
                // 登入成功，進行後續操作
                console.log(response.Data);
                router.push({ name: 'Home' });
            }
            else {
                // 登入失敗，顯示錯誤訊息
                errorMessage.value = response.Data ?? response.Message;
            }
        }
        catch (error: any) {
            errorMessage.value = error.message;
        }

        loading.value = false;
    };
</script>