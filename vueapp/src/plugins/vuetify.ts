
import 'vuetify/styles'
import { createVuetify } from 'vuetify'
import type { ThemeDefinition } from "vuetify";
import * as components from 'vuetify/components'
import * as directives from 'vuetify/directives'

const Lighttheme: ThemeDefinition = {
    variables: {},
    colors: {
        primary: "#e65622",
        info: "#f7f7f7",
        success: "#05b187",
        accent: "#22668D",
        warning: "#f8f9fa",
        error: "#fc4b6c",
        secondary: "#199dba",
        customColor1: "#ededed"
    },
};

const vuetify = createVuetify({
    components,
    directives,
    theme: {
        themes: {
            light: Lighttheme,
        },
    },
    defaults: {
        VBtn: {
            color: "primary",
            rounded: "md",
            flat: true,
            fontWeight: "400",
            letterSpacing: "0",
        },
        VCard: {
            flat: true,
            elevation: 10,
        },
    },
})

export default vuetify;