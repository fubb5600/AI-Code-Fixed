<template>
    <v-form ref="loginFormRef" @submit.prevent="login">
        <v-container>
            <v-row class="d-flex mb-3">
                <v-col cols="12">
                    <div class="font-weight-bold mb-1">帳號</div>
                    <v-text-field v-model="loginForm.Account"
                                  :readonly="loading"
                                  :rules="rules.required"
                                  label="請輸入EMAIL"
                                  single-line
                                  variant="outlined"
                                  clearable></v-text-field>
                </v-col>
                <v-col cols="12">
                    <div class="font-weight-bold mb-1">密碼</div>
                    <v-text-field v-model="loginForm.Password"
                                  :readonly="loading"
                                  :rules="rules.required"
                                  label="請輸入密碼"
                                  single-line
                                  variant="outlined"
                                  clearable></v-text-field>
                </v-col>
                <v-col cols="12" class="pt-0 mt-5">
                    <v-btn type="submit"
                           block
                           :loading="loading"
                           color="white"
                           variant="flat">
                        登入
                    </v-btn>
                </v-col>
            </v-row>


            <br />
            <v-row>
                <v-col cols="12">
                    <v-alert v-if="errorMessage" type="error" class="text-center">{{ errorMessage }}</v-alert>
                </v-col>
            </v-row>
        </v-container>
    </v-form>
</template>


<script setup lang="ts">
    import { ref, defineProps, defineEmits } from 'vue';
    import { useRouter } from 'vue-router';
    import { get, post, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type LoginViewModel } from '@/types/apiInterface';
    import { type SignInViewModel } from '@/types/apiInterface';
    import { useStore } from 'vuex';

    const router = useRouter();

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
    const loginForm = ref<LoginViewModel>({
        Account: '',
        Password: '',
    });

    const errorMessage = ref('');
    const rules = ref(RULES);

    const stroe = useStore();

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
                const jwtToken = response.Data;
                localStorage.setItem('jwtToken', jwtToken);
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

    const getAuth = async () => {
        let res = await axios.get('/api/GroupAuth/user');
        if (res.data.code == 200) {
            VueCookies.set("UserInfoID", res.data.result.userInfoID, "2h");
            VueCookies.set("GroupID", res.data.result.groupID, "2h");
            this.$store.commit('SET_AUTH', res.data.result)
        }
    };
</script>

<style scoped>
    .v-btn {
        border-radius: 4px !important;
    }
</style>