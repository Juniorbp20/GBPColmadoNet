plugins {
    alias(libs.plugins.android.application)
    alias(libs.plugins.kotlin.compose)
    alias(libs.plugins.kotlin.serialization)
}

android {
    namespace = "com.gbpcolmadonet.app"
    compileSdk {
        // Compose 1.13 pide la API 37.1 o más nueva.
        version = release(37) {
            minorApiLevel = 2
        }
    }

    defaultConfig {
        applicationId = "com.gbpcolmadonet.app"
        minSdk = 26
        targetSdk = 37
        versionCode = 9
        versionName = "1.5.1"
    }

    // Clave propia del colmado, si se da por variables de entorno (la usa el flujo de GitHub Actions).
    // Con la misma clave, cada versión nueva se instala encima de la anterior sin desinstalar.
    val almacen = providers.environmentVariable("ANDROID_KEYSTORE_FILE").orNull
    signingConfigs {
        if (almacen != null) {
            create("colmado") {
                storeFile = file(almacen)
                storePassword = providers.environmentVariable("ANDROID_KEYSTORE_PASSWORD").get()
                keyAlias = providers.environmentVariable("ANDROID_KEY_ALIAS").get()
                keyPassword = providers.environmentVariable("ANDROID_KEY_PASSWORD").get()
            }
        }
    }

    buildTypes {
        release {
            // Sin R8: el APK optimizado se cerraba al abrir. Así lleva el mismo código que se prueba.
            isMinifyEnabled = false
            // Sin clave propia se firma con la de depuración de la PC que compila: sirve para instalarlo
            // directo, pero cada PC tiene la suya y un APK no se instala encima de otro de otra PC.
            signingConfig = signingConfigs.getByName(if (almacen != null) "colmado" else "debug")
        }
    }
    compileOptions {
        sourceCompatibility = JavaVersion.VERSION_17
        targetCompatibility = JavaVersion.VERSION_17
    }
    // Robolectric necesita los recursos para abrir la app en las pruebas.
    testOptions { unitTests.isIncludeAndroidResources = true }
    buildFeatures {
        compose = true
    }
}

dependencies {
    implementation(platform(libs.androidx.compose.bom))
    implementation(libs.androidx.compose.ui)
    implementation(libs.androidx.compose.ui.tooling.preview)
    implementation(libs.androidx.compose.material3)
    implementation(libs.androidx.activity.compose)
    implementation(libs.androidx.lifecycle.viewmodel.compose)
    implementation(libs.androidx.lifecycle.runtime.compose)
    implementation(libs.okhttp)
    implementation(libs.kotlinx.serialization.json)
    implementation(libs.kotlinx.coroutines.android)
    implementation(libs.play.services.code.scanner)
    debugImplementation(libs.androidx.compose.ui.tooling)
    testImplementation(libs.junit)
    testImplementation(libs.robolectric) {
        // Runtime nativo (SQLite, gráficos): la app no lo usa y pesa mucho.
        exclude(group = "org.robolectric", module = "nativeruntime-dist-compat")
    }
    testImplementation(libs.androidx.test.core)
}
