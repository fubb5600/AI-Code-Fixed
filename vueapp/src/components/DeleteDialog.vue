<template>
    <v-dialog v-model="dialogVisible" max-width="500px" @click:outside="closeDialog">
        <v-card class="mx-auto"
                elevation="16"
                :title="title">

            <v-divider></v-divider>

            <div class="py-12 text-center">
                <v-icon class="mb-5"
                        color="error"
                        size="112">mdi-alert-circle-outline</v-icon>
                <h2 class="text-h4 mb-6 font-weight-bold">確認刪除選取的資料 ?</h2>
            </div>

            <v-divider></v-divider>

            <div class="text-end px-6 py-5">
                <v-btn class="me-2" color="error" variant="flat" @click="deleteData">確認</v-btn>
                <v-btn color="error" variant="outlined" @click="closeDialog">關閉</v-btn>
            </div>
        </v-card>
    </v-dialog>
</template>


<script setup lang="ts">
    import { ref, watch, defineProps, defineEmits } from 'vue';

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
            default: null,
        },
        deleteParameter: {
            type: Array as any,
            required: true,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Number[]],
    }>();

    const dialogVisible = ref(false);
    const userInfoId = ref<number[]>([]);


    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.deleteParameter, (newVal) => {
        if(Array.isArray(newVal)){
            userInfoId.value = newVal;
        }
        else{
            userInfoId.value = [newVal];
        }
    });

    const deleteData = () => {
        emit('result', userInfoId.value);
        closeDialog();
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };

</script>
