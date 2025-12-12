<template>
    <v-card class="custom-outlined-card mt-5" variant="outlined">
        <v-data-table v-model="selected"
                      :headers="headers"
                      :items="props.data"
                      item-value="Id"
                      :sort-by="[{ key: 'SignInDate', order: 'desc' }]"
                      return-object
                      show-select>
            <template v-slot:item.SignInDate="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
            </template>
            <template v-slot:item.Action="{ item }">
                <v-icon v-permission="[20]" color="primary" @click="editSignIn(item)">mdi-lead-pencil</v-icon>
                <v-icon v-permission="[21]" color="primary" @click="deleteSignIn(item.Id)">mdi-delete</v-icon>
            </template>
        </v-data-table>
    </v-card>

    <SignInEditDialog v-model="signInEditDialog.visible" @result="signInDialogResult" :add="signInEditDialog.add" :edit="signInEditDialog.edit" />
</template>

<script setup lang="ts">
    import { ref, watch, defineProps } from 'vue';
    import { type SignIn } from '@/types/apiInterface';
    import { type SignInAddDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import SignInEditDialog from '@/components/main/field/SignInEditDialog.vue';

    const props = defineProps({
        data: {
            type: Object as () => SignIn[] | null,
            required: true
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
        'select': [val: Number],
        'delete': [val: Number]
    }>();

    const actionMode = ref('');
    const selected = ref([]);
    const headers = ref([
        { title: '登入時間', key: 'SignInDate' },
        { title: '人員', key: 'UserInfo.EnglishName', sortable: false },
        { title: '備註', key: 'Memo', sortable: false },
        { title: '動作', key: 'Action', sortable: false, align: 'center' }
    ]);
    const signInEditDialog = ref<SignInAddDialogConfig>({
        visible: false,
        add: null,
        edit: null,
    });

    watch(() => selected.value, (newVal: any) => {        
        emit('select', newVal);
    });

    const editSignIn = (signIn: SignIn) => {
        actionMode.value = '更新';
        signInEditDialog.value.edit = signIn;
        signInEditDialog.value.visible = true;
    };

    const deleteSignIn = (Id: number) => {
        emit('delete', Id);
    };

    const signInDialogResult = (isSuccess: boolean) => {
        if (isSuccess) {
            confirmResult(true);
        }
        else {
            confirmResult(false);
        }
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
    };
</script>