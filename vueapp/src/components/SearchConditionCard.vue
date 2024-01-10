<template>
    <v-col cols="3">
        <div class="font-weight-bold">日期(起)</div>
        <v-text-field v-model="sDateS"
                      type="date"
                      density="compact"
                      variant="outlined"
                      clearable
                      hide-details
                      @update:modelValue="updateValue">
        </v-text-field>
    </v-col>
    <v-col cols="3">
        <div class="font-weight-bold">日期(迄)</div>
        <v-text-field v-model="sDateE"
                      type="date"
                      density="compact"
                      variant="outlined"
                      clearable
                      hide-details
                      @update:modelValue="updateValue">
        </v-text-field>
    </v-col>
    <v-col cols="3">
        <div class="font-weight-bold">員工</div>
        <v-select v-model="sUser"
                  :items="userItems"
                  item-title="text"
                  item-value="value"
                  density="compact"
                   variant="outlined"
                  hide-details
                  @update:modelValue="updateValue">
        </v-select>
    </v-col>
    <v-col cols="3">
        <div class="font-weight-bold">快速查詢</div>
        <v-select v-model="sTimePeriord"
                  :items="timeItems"
                  item-title="text"
                  item-value="value"
                  density="compact"
                  variant="outlined"
                  hide-details
                  @update:modelValue="updateValue">
        </v-select>
    </v-col>
</template>

<script setup lang="ts">
    import { ref, onMounted, defineEmits } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { type UserInfo } from '@/types/apiInterface';

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: any],
    }>();

    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const sDateS = ref('');
    const sDateE = ref('');
    const sUser = ref(0);
    const userItems = ref<SelectedOption[]>([]);
    const sTimePeriord = ref('全部');
    const timeItems = ref(['全部', '今日', '最近一週', '本月', '上個月', '上週']);
    const searchCondition = ref({
        sDateS: '',
        sDateE: '',
        sUser: 0,
        sTimePeriord: '',
    });


    onMounted(async () => {
        await getUser();
    });

    const getUser = async () => {
        const url = '/api/Main/UserInfo/GetByUser';
        const param = { Id: sUser.value };

        try {
            const response: ApiResponse<UserInfo[]> = await get<UserInfo[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.EnglishName,
                        value: item.Id,
                    }));
                    userItems.value = [{ text: '全部', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const updateValue = () => {
        searchCondition.value = {
            sDateS: sDateS.value,
            sDateE: sDateE.value,
            sUser: sUser.value,
            sTimePeriord: sTimePeriord.value
        }

        emit('result', searchCondition.value); //傳給父組件
    };
</script>

